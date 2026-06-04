using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Domain.Entities
{
    public class Wallet
    {
        // 소유자
        public long UserId { get; private set; }

        // 잔액
        public int Balance { get; private set; }

        // 낙관적 동시성 제어용 버전
        public int Version { get; private set; }

        // 마지막 갱신 시각 (UTC)
        public DateTime UpdatedAt { get; private set; }

        private Wallet() { }

        // 지갑 생성
        public static Wallet Create(long userId) 
        {
            return new Wallet
            {
                UserId = userId,
                Balance = 0,
                UpdatedAt = DateTime.UtcNow,
            };
        }

        // 코인 추가
        public void Credit(int amount)
        {
            if(amount <= 0)
            {
                throw new ArgumentException("Credit amount must be positive.", nameof(amount));
            }

            Balance += amount;
            Version++;
            UpdatedAt = DateTime.UtcNow;
        }

        // 코인 차감
        public void Debit(int amount) {
            if (amount <= 0)
                throw new ArgumentException("Debit amount must be positive.", nameof(amount));
            if (Balance < amount)
                throw new InvalidOperationException("Insufficient balance.");

            Balance -= amount;
            Version++;
            UpdatedAt = DateTime.UtcNow;
        }

    }
}
