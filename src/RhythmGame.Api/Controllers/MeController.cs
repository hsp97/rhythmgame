using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Common;
using RhythmGame.Application.Gacha;
using RhythmGame.Application.Inventorys;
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
        private readonly GetGachaUseCase _getGachaUseCase;

        public MeController(
            ICurrentUserService currentUser,
            GetWalletsUseCase getWalletsUseCase,
            GetInventoryUseCase getInventoryUseCase,
            GetGachaUseCase getGachaUseCase
            )
        {
            _currentUser = currentUser;
            _getWalletsUseCase = getWalletsUseCase;
            _getInventoryUseCase = getInventoryUseCase;
            _getGachaUseCase = getGachaUseCase;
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
            if(_currentUser.UserId is not long userId)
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

        }

    }
}