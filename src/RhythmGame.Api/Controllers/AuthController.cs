
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Auth;

namespace RhythmGame.Api.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IRegisterUserUseCase _registerUserUseCase;

        public AuthController(IRegisterUserUseCase registerUserUseCase)
        {
            _registerUserUseCase = registerUserUseCase;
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
    }
}