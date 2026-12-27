using RhythmGame.Application.Common;
using RhythmGame.Application.Ranking;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Play;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace RhythmGame.Application.Play
{
    public class CompletePlaySessionUseCase
    {
        private readonly IPlayRepository _playRepository;
        private readonly ISongRepository _songRepository;
        private readonly IWalletRepository _walletRepository;
        private readonly PlayResultEvaluator _evaluator;
        private readonly IUnitOfWork _uow;

        private readonly PlayResultValidator _validator;
        private readonly IRankingService _rankingService;
        private readonly ILogger<CompletePlaySessionUseCase> _logger;
        // 플레이 완료
        public CompletePlaySessionUseCase(
            IPlayRepository playRepository,
            ISongRepository songRepository,
            IWalletRepository walletRepository,
            PlayResultEvaluator evaluator,
            IUnitOfWork uow,
            PlayResultValidator validator,
            IRankingService rankingService,
            ILogger<CompletePlaySessionUseCase> logger
            )
        {
            _playRepository = playRepository;
            _songRepository = songRepository;
            _walletRepository = walletRepository;
            _evaluator = evaluator;
            _uow = uow;
            _validator = validator;
            _rankingService = rankingService;
            _logger = logger;
        }

        public async Task<PlayCompleteResponse> ExecuteAsync(
                long userId, 
                Guid sessionToken,
                int perfect,
                int great,
                int good,
                int miss,
                int maxCombo,
                CancellationToken ct = default
            )
        {
            var session = await _playRepository.GetBySessionTokenAsync(sessionToken, ct);
            if (session == null || session.UserId != userId)
            {
                throw new PlaySessionNotFoundException();
            }

            // 보상 받았으면 예외처리
            if( session.RewardClaimed)
            {
                throw new RewardAlreadyClaimedException();
            }

            if (session.IsExpired(DateTime.UtcNow)) 
            {
                throw new PlaySessionExpiredException();
            }

            var song = await _songRepository.GetByIdAsync(session.SongId, ct) ?? throw new SongNotFoundException(session.SongId);

            // 기대 노트 수는 세션에 박힌 (키모드, 난이도) 채보에서 가져온다.
            var chart = song.FindChart(session.KeyMode, session.Difficulty)
                ?? throw new SongChartNotFoundException(song.Id, session.KeyMode, session.Difficulty);

            int expectedNoteCount = chart.NoteCount;

            // 검증
            var validation = _validator.Validate(perfect, great, good, miss, maxCombo, expectedNoteCount);
            if (!validation.IsValid)
            {
                var detail = JsonSerializer.Serialize(new {
                    perfect = perfect,
                    great = great,
                    good = good,
                    miss = miss,
                    maxCombo = maxCombo,
                    expectedNoteCount = expectedNoteCount,
                    keyMode = session.KeyMode,
                    difficulty = session.Difficulty.ToString(),
                    songId = song.Id
                });

                // 로그 추가
                _playRepository.AddSuspiciousLog(SuspiciousLog.Create(userId, validation.Reason ?? "unknown", detail));

                await _uow.SaveChangesAsync(ct);

                throw new CheatDetectedException(validation.Reason ?? "unknown");
            }

            // 시간 개연성 체크
            // 정밀 체크는 입력 타임라인 재판정(chart_hash) 해야됨
            const double MinPlayRatio = 0.7;

            var elapsed = DateTime.UtcNow - session.StartedAt;
            double minPlaySec = song.DurationMs / 1000.0 * MinPlayRatio;    // 곡 길이의 70%

            // 세션 시작 시간이 현저하게 낮은 경우 체크
            if(elapsed.TotalSeconds < minPlaySec)
            {
                var detail = JsonSerializer.Serialize(new
                {
                    elapsed = elapsed.TotalSeconds,
                    minPlaySec = minPlaySec,
                    durationMs = song.DurationMs,
                    keyMode = session.KeyMode,
                    difficulty = session.Difficulty.ToString(),
                    songId = song.Id
                });

                // reason은 집계·알림에 쓰는 기계용 키라 다른 코드(summary_mismatch 등)와 같이 영문으로 고정
                _playRepository.AddSuspiciousLog(SuspiciousLog.Create(userId, "too_fast_complete", detail));
                await _uow.SaveChangesAsync(ct);
                throw new CheatDetectedException("too_fast_complete");
            }

            // 점수 보상 계산
            var eval = _evaluator.Evaluate(perfect, great, good, miss, expectedNoteCount);

            var wallet = await _walletRepository.GetByUserIdAsync(userId, ct) ?? throw new InvalidOperationException("지갑 없음");

            // 점수 기록 + 보상 지급시 로그 추가 + 보상 지급 여부 전환
            await using var tx = await _uow.BeginTransactionAsync(ct);
            try
            {
                var score = Score.Create(userId, song.Id, eval.ScoreValue, perfect, great, good, miss, maxCombo, session.KeyMode, session.Difficulty);
                _playRepository.AddScore(score);

                if (eval.RewardCoin > 0) 
                {
                    wallet.Credit(eval.RewardCoin);
                    _walletRepository.AddCoinGrant(CoinGrant.Create(userId, eval.RewardCoin, CoinGrantReason.PlayReward, session.Id));
                }

                session.ClaimReward();

                await _uow.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }

            // 랭킹 캐시 업데이트
            // 실패해도 보상은 주도록
            try
            {
                await _rankingService.UpdateScoreAsync(song.Id, session.KeyMode, session.Difficulty, userId, eval.ScoreValue);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "랭킹 캐시 갱신 실패 songId={SongId} userId={UserId}", song.Id, userId);
            }
            
            return new PlayCompleteResponse(eval.ScoreValue, eval.RewardCoin, wallet.Balance);

        }
    }
}
