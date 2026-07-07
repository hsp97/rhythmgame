
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Auth;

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

        public AuthController(RegisterUserUseCase registerUserUseCase, LoginUserUseCase loginUserUseCase, GoogleLoginUseCase googleLoginUseCase)
        {
            _registerUserUseCase = registerUserUseCase;
            _loginUserUseCase = loginUserUseCase;
            _googleLoginUseCase = googleLoginUseCase;
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterUserResponse>> Register(
            [FromBody] RegisterUserRequest request,
            CancellationToken ct
            )
        {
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