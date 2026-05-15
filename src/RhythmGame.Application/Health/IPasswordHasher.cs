using System;

namespace RhythmGame.Application.Auth
{
    public interface IPasswordHasher
    {
        // 해시
        string Hash(string plain);

        // 검증
        bool Verify(string plain, string hash);
    }
}