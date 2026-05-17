using System.ComponentModel.DataAnnotations;

namespace RhythmGame.Application.Auth
{
    public record LoginUserRequest(
        [Required, StringLength(32)]
        string Username,

        [Required, StringLength(32, MinimumLength=8)]
        string Password
        );
}