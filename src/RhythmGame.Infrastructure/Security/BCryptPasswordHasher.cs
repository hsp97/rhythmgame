
using RhythmGame.Application.Auth;

namespace RhythmGame.Infrastructure.Security
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        // 해시 강도
        private const int WorkFactor = 12;

        public string Hash(string plain)
        {
            return BCrypt.Net.BCrypt.HashPassword(plain, WorkFactor);
        }

        public bool Verify(string plain, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(plain, hash);
        }
    }
}