using System;
using System.ComponentModel.DataAnnotations;

namespace RhythmGame.Application.Auth
{
    public record RegisterUserResponse(
        long Id,
        string Username,
        DateTime CreatedAt
        );
}
