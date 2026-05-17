using RhythmGame.Domain.Entities;
using System.CodeDom.Compiler;

namespace RhythmGame.Application.Auth
{
    public interface IJwtTokenGenerator
    {
        (string Token, DateTime ExpiresAtUtc) Generate(User user);
    }
}