using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Common;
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

        public MeController(
            ICurrentUserService currentUser,
            IGetWalletsUseCase getWalletsUseCase
            )
        {
            _currentUser = currentUser;
            _getWalletsUseCase = getWalletsUseCase;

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
            return Ok();
        }

    }
}