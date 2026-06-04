using System;
using System.Collections.Generic;
using System.Text;

// 천장 로직이 엔티티 안에 캡슐화 — Accumulate, CanExchange, Exchange.
// 외부에서 pity.Points = 999 같은 조작 불가.
namespace RhythmGame.Domain.Entities
{
    /// 유저별 천장(Pity) 카운터. 가챠 1회당 포인트 1 적립,
    /// 10 포인트 도달 시 원하는 곡을 확정 교환할 수 있다.
    public class PityCounter
    {
        // 천장 교환에 필요한 포인트 수
        public const int RequiredPoints = 10;

        public long UserId { get; private set; }

        // 현재 적립된 천장 포인트
        public int Points { get; private set; }

        // 낙관적 락 버전
        public int Version { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        private PityCounter() { }

        public static PityCounter Create(long userId)
        {
            return new PityCounter
            {
                UserId = userId,
                Points = 0,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public void Accumulate()
        {
            Points++;
            Version++;
            UpdatedAt = DateTime.UtcNow;
        }

        // 천장 교환 가능 여부
        public bool CanExchange() => Points >= RequiredPoints;

        public void Exchange()
        {
            if (!CanExchange())
                throw new InvalidOperationException(
                    $"Not enough pity points. Required: {RequiredPoints}, Current: {Points}.");

            Points -= RequiredPoints;
            Version++;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
