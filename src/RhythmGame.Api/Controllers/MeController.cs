using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Common;
using RhythmGame.Application.Inventorys;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Users;
using RhythmGame.Application.Wallets;

namespace RhythmGame.Api.Controllers
{
    [ApiController]
    [Route("me")]
    [Authorize]
    public class MeController : ControllerBase
    {
        private readonly ICurrentUserService _currentUser;
        private readonly IGetWalletsUseCase _getWalletsUseCase;
        private readonly IGetInventoryUseCase _getInventoryUseCase;

        public MeController(
            ICurrentUserService currentUser,
            IGetWalletsUseCase getWalletsUseCase,
            IGetInventoryUseCase getInventoryUseCase
            )
        {
            _currentUser = currentUser;
            _getWalletsUseCase = getWalletsUseCase;
            _getInventoryUseCase = getInventoryUseCase;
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

    }
}