using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Common;
using RhythmGame.Application.Gacha;
using RhythmGame.Application.Inventorys;
using RhythmGame.Application.Play;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Users;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Api.Controllers
{
    [ApiController]
    [Route("me")]
    [Authorize]
    public class MeController : ControllerBase
    {
        private readonly ICurrentUserService _currentUser;
        private readonly GetWalletsUseCase _getWalletsUseCase;
        private readonly GetInventoryUseCase _getInventoryUseCase;
        private readonly PullGachaUseCase _getGachaUseCase;
        private readonly ExchangePityUseCase _exchangePityUseCase;
        private readonly GetPityStatusUseCase _getPityStatusUseCase;
        private readonly GetGachaHistoryUseCase _getGachaHistoryUseCase;
        private readonly StartPlaySessionUseCase _startPlaySessionUseCase;
        private readonly CompletePlaySessionUseCase _completePlaySessionUseCase;
        private readonly GetClearRecordsUseCase _getClearRecordsUseCase;
        private readonly IRateLimiter _rateLimiter;

        public MeController(
            ICurrentUserService currentUser,
            GetWalletsUseCase getWalletsUseCase,
            GetInventoryUseCase getInventoryUseCase,
            PullGachaUseCase getGachaUseCase,
            ExchangePityUseCase exchangePityUseCase,
            GetPityStatusUseCase getPityStatusUseCase,
            GetGachaHistoryUseCase getGachaHistoryUseCase,
            StartPlaySessionUseCase startPlaySessionUseCase,
            CompletePlaySessionUseCase completePlaySessionUseCase,
            GetClearRecordsUseCase getClearRecordsUseCase,
            IRateLimiter rateLimiter
            )
        {
            _currentUser = currentUser;
            _getWalletsUseCase = getWalletsUseCase;
            _getInventoryUseCase = getInventoryUseCase;
            _getGachaUseCase = getGachaUseCase;
            _exchangePityUseCase = exchangePityUseCase;
            _getPityStatusUseCase = getPityStatusUseCase;
            _getGachaHistoryUseCase = getGachaHistoryUseCase;
            _startPlaySessionUseCase = startPlaySessionUseCase;
            _completePlaySessionUseCase = completePlaySessionUseCase;
            _getClearRecordsUseCase = getClearRecordsUseCase;
            _rateLimiter = rateLimiter;
        }

        [HttpGet("wallet")]
        public async Task<ActionResult<WalletDto>> GetMeWallet(CancellationToken ct = default)
        {
            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            var wallet = await _getWalletsUseCase.ExecuteAsync(userId, ct);
            return Ok(wallet);
        }

        [HttpGet("inventory")]
        public async Task<ActionResult<IReadOnlyList<SongDto>>> GetMeInventory(CancellationToken ct = default)
        {
            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            var items = await _getInventoryUseCase.ExecuteAsync(userId, ct);

            return Ok(items);
        }

        [HttpPost("pullGacha")]
        public async Task<ActionResult<GachaDto>> Pull(
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            CancellationToken ct)
        {
            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                return BadRequest("멱등성 키 없음");
            }

            // 분당 10회 요청 limit
            if(!await _rateLimiter.TryAcquireAsync($"ratelimit:gacha:{userId}", 10, 60))
            {
                return StatusCode(429); // too many request
            }

            try
            {
                var result = await _getGachaUseCase.ExecuteAsync(userId, idempotencyKey, ct);
                return Ok(result);

            }
            catch (InsufficientCoinException ex)
            {
                return StatusCode(402, new { ex.Required, ex.Current }); // 돈없음
            }
            catch (ConcurrencyConflictException)
            {
                return Conflict(); // 409 — 동시 가챠 충돌, 클라가 재시도
            }
            catch (IdempotencyConflictException)
            {
                return Conflict();   // 409 — 동시 중복 요청. 클라가 재시도하면 멱등 캐시(상단)로 200
            }
            catch (GachaPoolEmptyException ex)
            {
                return StatusCode(422, new { error = ex.Message });  // 처리된 응답 → 클라 안 멈춤
            }
        }

        public record PityExchangeRequest(int SongId);  // 천장 조회 request

        // 천장 교환
        [HttpPost("pity/exchange")]
        public async Task<ActionResult<ExchangePityDto>> ExchangePity(
            [FromBody] PityExchangeRequest body, CancellationToken ct
            )
        {
            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            try
            {
                var result = await _exchangePityUseCase.ExecuteAsync(userId, body.SongId, ct);

                return Ok(result);
            }
            catch (InsufficientCoinException ex)
            {
                return StatusCode(409, new { ex.Required, ex.Current }); // 천장 미달
            }
            catch (SongNotFoundException)
            {
                return NotFound();                                        // 404
            }
            catch (AlreadyOwnedException ex)
            {
                return Conflict(new { ex.SongId });                       // 409
            }

        }

        // 천장 상태 조회(포인트, 교환가능 여부)
        [HttpGet("pity")]
        public async Task<ActionResult<PityStatusDto>> PityStatus(CancellationToken ct)
        {
            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            var result = await _getPityStatusUseCase.ExecuteAsync(userId, ct);

            return Ok(result);
        }

        // 가챠 이력 조회 최근 20개
        [HttpGet("gacha/history")]
        public async Task<ActionResult<IReadOnlyList<GachaHistoryItemDto>>> GachaHistory(CancellationToken ct = default)
        {
            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            var history = await _getGachaHistoryUseCase.ExecuteAsync(userId, ct);

            return Ok(history);
        }

        // 채보별 내 최고 클리어율 (클리어한 채보만)
        [HttpGet("records")]
        public async Task<ActionResult<IReadOnlyList<ClearRecordDto>>> ClearRecords(CancellationToken ct = default)
        {
            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            return Ok(await _getClearRecordsUseCase.ExecuteAsync(userId, ct));
        }

        // 플레이 시작
        public record PlayStartRequest(int SongId, int? KeyMode, string? Difficulty);


        [HttpPost("play/start")]
        public async Task<ActionResult<PlayStartResponse>> PlayStart(
            [FromBody] PlayStartRequest body, CancellationToken ct
            )
        {
            if(_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            var keyMode = body.KeyMode ?? 6;
            if (keyMode != 4 && keyMode != 6)
            {
                return BadRequest("keyMode는 4 또는 6");
            }

            if (!Enum.TryParse<SongDifficulty>(body.Difficulty ?? "Normal", ignoreCase: true, out var difficulty)
                || !Enum.IsDefined(difficulty))
            {
                return BadRequest("difficulty는 Easy, Normal, Hard 중 하나");
            }

            try
            {
                var result = await _startPlaySessionUseCase.ExecuteAsync(userId, body.SongId, keyMode, difficulty, ct);
                return Ok(result);
            }
            catch(SongNotFoundException)
            {
                // 404 곡 없음
                return NotFound();
            }
            catch (SongChartNotFoundException)
            {
                // 404 해당 키모드, 난이도의 채보 없음
                return NotFound();
            }
            catch (SongNotPlayableException)
            {
                // 플레이 불가 409
                return Conflict();
            }
            catch (SongNotOwnedException)
            {
                // 권한 없음 403
                return Forbid();
            }            
        }

        // 플레이 완료
        // KeyMode는 세션에 박혀 있으므로 더 이상 받지 않는다.
        // 구 클라가 계속 보내도 STJ가 알 수 없는 멤버를 무시하므로 깨지지 않는다.
        public record PlayCompleteRequest(Guid SessionToken, int Perfect, int Great, int Good, int Miss, int MaxCombo);

        [HttpPost("play/complete")]
        public async Task<ActionResult<PlayCompleteResponse>> PlayComplete(
            [FromBody] PlayCompleteRequest body, CancellationToken ct
            )
        {
            if(_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            try
            {
                var result = await _completePlaySessionUseCase.ExecuteAsync(userId, body.SessionToken, body.Perfect, body.Great, body.Good, body.Miss, body.MaxCombo, ct);
                return Ok(result);
            }
            catch (PlaySessionNotFoundException)
            {
                return NotFound();
            }
            catch (PlaySessionExpiredException)
            {
                return StatusCode(409); // 세션만료
            }
            catch (RewardAlreadyClaimedException)
            {
                return Conflict();  // 봉상 받음
            }
            catch (ConcurrencyConflictException)
            {
                return Conflict();  // 동시 충돌
            }
            catch (SongNotFoundException)
            {
                return NotFound();
            }
            catch (SongChartNotFoundException)
            {
                return NotFound();
            }
            catch (CheatDetectedException ex)
            {
                return BadRequest(new { ex.Reason });
            }
        }
    }
}