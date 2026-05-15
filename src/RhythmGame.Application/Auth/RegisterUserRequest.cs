using System;
using System.ComponentModel.DataAnnotations;

namespace RhythmGame.Application.Auth
{
	public record RegisterUserRequest(
		[Required, StringLength(32, MinimumLength =3)]
		string Username,

        [Required, StringLength(64, MinimumLength = 8)]
		string Password
        );
}
