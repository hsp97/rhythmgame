using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Domain.Entities
{
    public class GachaPull
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }

        public int SongId { get; private set; }

        public int CoinCost { get; private set; }

        // 이미 보유. 보유 곡이 뽑히던 시절의 이력용이며 새 이력은 항상 false
        public bool WasDuplicate { get; private set; }

        // 중복 환원 코인. 위와 같은 이력용이며 새 이력은 항상 0
        public int RefundedCoin {  get; private set; }

        // 멱등성 키
        public string IdempotencyKey { get; private set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }

        private GachaPull() { }

        public static GachaPull Create(
            long userId,
            int songId,
            int coinCost,
            string idempotencyKey)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
                throw new ArgumentException("Idempotency key is required.", nameof(idempotencyKey));

            return new GachaPull
            {
                UserId = userId,
                SongId = songId,
                CoinCost = coinCost,
                IdempotencyKey = idempotencyKey,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
