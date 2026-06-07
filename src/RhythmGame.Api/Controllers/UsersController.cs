using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Common;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Users;
using RhythmGame.Application.Wallets;

namespace RhythmGame.Api.Controllers
{
    [ApiController]
    [Route("users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ICurrentUserService _currentUser;

        // 과한 인터페이스 제거
        // private readonly IGetUserProfileUseCase _getUserProfileUseCase;  
        private readonly GetUserProfileUseCase _getUserProfileUseCase;
        private readonly GetWalletsUseCase _getWalletsUseCase;

        public UsersController(
            ICurrentUserService currentUser,
            GetWalletsUseCase getWalletsUseCase,
            GetUserProfileUseCase getUserProfileUseCase
            )
        {
            _getUserProfileUseCase = getUserProfileUseCase;
            _currentUser = currentUser;
            _getWalletsUseCase = getWalletsUseCase;
        }

        // 로그인한 사용자 조회
        [HttpGet("me")]
        public async Task<ActionResult<UserProfileDto>> GetMe(CancellationToken ct)
        {
            Console.WriteLine("====== CLAIMS DEBUG ======");
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"  Type='{claim.Type}'  Value='{claim.Value}'");
            }
            Console.WriteLine($"  IsAuthenticated: {User.Identity?.IsAuthenticated}");
            Console.WriteLine($"  _currentUser.UserId: {_currentUser.UserId}");
            Console.WriteLine($"  _currentUser.Username: {_currentUser.Username}");
            Console.WriteLine("==========================");

            if (_currentUser.UserId is not long userId)
            {
                return Unauthorized();
            }

            /*
             * 위와 같은 효과
             * UserId 가 long이 아니면 userId = _currentUser.UserId 해준다
            if (_currentUser.UserId == null)
            {
                return Unauthorized();
            }
            var userId = _currentUser.UserId.Value;  // null 아니니까 .Value로 꺼냄
            */

            try
            {
                var profile = await _getUserProfileUseCase.ExecuteAsync(userId);
                return Ok(profile);
            }
            catch (UserNotFoundException) 
            {
                return NotFound();
            }
        }
    }
}