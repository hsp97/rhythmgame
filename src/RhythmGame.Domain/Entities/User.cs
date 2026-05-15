using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace RhythmGame.Domain.Entities
{
    public class User
    {
        public long Id { get; private set; }

        public string Username { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }

        public DateTime? LastLoginAt { get; private set; }

        // EF Core 인스턴스 생성 시 사용하는 비공개 생성자
        private User() { }

        public static User Create(string username, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentNullException("유저 이름 필수", nameof(username));
            }
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentNullException("비밀번호 필수", nameof(passwordHash));
            }

            return new User
            {
                Username = username,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void MarkLogin()
        {
            LastLoginAt = DateTime.UtcNow;
        }
    }
}
