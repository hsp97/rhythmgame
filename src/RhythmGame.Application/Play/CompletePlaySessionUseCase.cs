using RhythmGame.Application.Common;
using RhythmGame.Application.Ranking;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Play;
using System.Text.Json;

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
        // 플레이 완료
        public CompletePlaySessionUseCase(
            IPlayRepository playRepository,
            ISongRepository songRepository,
            IWalletRepository walletRepository,
            PlayResultEvaluator evaluator,
            IUnitOfWork uow,
            PlayResultValidator validator,
            IRankingService rankingService
            )
        {
            _playRepository = playRepository;
            _songRepository = songRepository;
            _walletRepository = walletRepository;
            _evaluator = evaluator;
            _uow = uow;
            _validator = validator;
            _rankingService = rankingService;
        }

        public async Task<PlayCompleteResponse> ExecuteAsync(
                long userId, 
                Guid sessionToken,
                int perfect,
                int great,
                int good,
                int miss,
                int maxCombo,
                int keyMode,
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

            // 모드별 기대 노트 수
            int expectedNoteCount = keyMode == 4 ? song.NoteCount4 : song.NoteCount;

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
                    songId = song.Id
                });

                // 로그 추가
                _playRepository.AddSuspiciousLog(SuspiciousLog.Create(userId, validation.Reason ?? "unknown", detail));

                await _uow.SaveChangesAsync(ct);

                throw new CheatDetectedException(validation.Reason ?? "unknown");
            }

            // 점수 보상 계산
            var eval = _evaluator.Evaluate(perfect, great, good, miss, expectedNoteCount);

            var wallet = await _walletRepository.GetByUserIdAsync(userId, ct) ?? throw new InvalidOperationException("지갑 없음");

            // 점수 기록 + 보상 지급시 로그 추가 + 보상 지급 여부 전환
            await using var tx = await _uow.BeginTransactionAsync(ct);
            try
            {
                var score = Score.Create(userId, song.Id, eval.ScoreValue, perfect, great, good, miss, maxCombo);
                _playRepository.AddScore(score);

                if (eval.RewardCoin > 0) 
                {
                    wallet.Credit(eval.RewardCoin);
                    _playRepository.AddCoinGrant(CoinGrant.Create(userId, eval.RewardCoin, CoinGrantReason.PlayReward, session.Id));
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
            try
            {
                await _rankingService.UpdateScoreAsync(song.Id, userId, eval.ScoreValue);
            }
            catch
            {
                // 실패해도 보상은 주도록
            }
            
            return new PlayCompleteResponse(eval.ScoreValue, eval.RewardCoin, wallet.Balance);

        }
    }
}
