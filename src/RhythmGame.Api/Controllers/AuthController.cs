
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Auth;
using RhythmGame.Application.Common;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Api.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        // 과한 인터페이스 제거
        // private readonly IRegisterUserUseCase _registerUserUseCase;
        // private readonly ILoginUserUseCase _loginUserUseCase;

        private readonly RegisterUserUseCase _registerUserUseCase;
        private readonly LoginUserUseCase _loginUserUseCase;
        private readonly GoogleLoginUseCase _googleLoginUseCase;
        private readonly IRateLimiter _rateLimiter;
        private readonly ClientRelease _release;

        private string ClientIp() => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        public AuthController(RegisterUserUseCase registerUserUseCase, LoginUserUseCase loginUserUseCase,
            GoogleLoginUseCase googleLoginUseCase, IRateLimiter rateLimiter, ClientRelease release)
        {
            _registerUserUseCase = registerUserUseCase;
            _loginUserUseCase = loginUserUseCase;
            _googleLoginUseCase = googleLoginUseCase;
            _rateLimiter = rateLimiter;
            _release = release;
        }

        // 화면을 열어 둔 사이 버전이 바뀌거나 사전 조회를 생략해도 토큰 발급 전에 검사한다.
        private ConflictObjectResult? CheckClientVersion()
        {
            if (_release.Matches(Request.Headers[ClientRelease.VersionHeader].ToString()))
            {
                return null;
            }

            return Conflict(new { code = "client_update_required", _release.LatestVersion });
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterUserResponse>> Register(
            [FromBody] RegisterUserRequest request,
            CancellationToken ct
            )
        {
            // IP당 분당 시도 제한 (브루트포스 방어)
            if (!await _rateLimiter.TryAcquireAsync($"ratelimit:register:{ClientIp()}", 5, 300))
                return StatusCode(429, new { error = "회원가입 시도가 너무 많습니다. 잠시 후 다시 시도하세요." });

            try
            {
                var response = await _registerUserUseCase.ExecuteAsync(request, ct);
                return Created(string.Empty, response);
                // return CreatedAtAction(nameof(Register), new { id = response.Id }, response);
            }
            catch (UsernameAlreadyTakenException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginUserResponse>> Login(
            [FromBody] LoginUserRequest request,
            CancellationToken ct
            )
        {
            // 아이디 로그인도 동일한 버전 정책을 적용한다.
            if (CheckClientVersion() is { } conflict)
            {
                return conflict;
            }

            // IP당 분당 시도 제한 (브루트포스 방어)
            if (!await _rateLimiter.TryAcquireAsync($"ratelimit:login:{ClientIp()}", 5, 300))
                return StatusCode(429, new { error = "로그인 시도가 너무 많습니다. 잠시 후 다시 시도하세요." });

            try
            {
                var response = await _loginUserUseCase.ExecuteAsync(request, ct);

                return Ok(response);
            }
            catch(InvalidCredentialsException ex)
            {
                return Unauthorized(new { error = ex.Message });
            }
        }

        [HttpPost("google")]
        public async Task<ActionResult<LoginUserResponse>> GoogleLogin(
            [FromBody] GoogleLoginRequest request,
            CancellationToken ct
            )
        {
            // 구버전 요청은 Google 인가 코드를 교환하기 전에 거부한다.
            if (CheckClientVersion() is { } conflict)
            {
                return conflict;
            }

            try
            {
                var response = await _googleLoginUseCase.ExecuteAsync(request.Code, request.CodeVerifier, request.RedirectUri, ct);
                return Ok(response);
            }
            catch(InvalidGoogleTokenException ex)
            {
                return Unauthorized(new { error = ex.Message });
            }
        }
    }
}
