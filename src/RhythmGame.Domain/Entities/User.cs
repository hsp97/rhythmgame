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

        // 소셜 유저는 비번이 없으므로 nullable로 변경
        public string? PasswordHash { get; private set; }
        public AuthProvider Provider { get; private set; }     // 로그인 수단
        public string? GoogleSub { get; private set; }         // 구글 고유 ID(sub)
        public string? Email { get; private set; }             //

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
                Provider = AuthProvider.Local,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void MarkLogin()
        {
            LastLoginAt = DateTime.UtcNow;
        }

        // 구글 로그인 유저 생성
        public static User CreaterGoogleUser(string googleSub, string email, string username)
        {
            if (string.IsNullOrWhiteSpace(googleSub)) 
            {
                throw new ArgumentException("구글 이메일 필수", nameof(googleSub));
            }

            return new User
            {
                Username = username,
                Email = email,
                GoogleSub = googleSub,
                Provider = AuthProvider.Google,
                PasswordHash = null,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
