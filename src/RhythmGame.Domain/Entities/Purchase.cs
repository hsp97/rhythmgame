using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Domain.Entities
{
    public class Purchase
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }
        public int SongId { get; private set; }
        public int Price { get; private set; }
        public string IdempotencyKey { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        private Purchase() { }

        public static Purchase Create(
            long userId,
            int songId,
            int price,
            string idempotencyKey
            )
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
                throw new ArgumentException("Idempotency key is required.", nameof(idempotencyKey));
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.", nameof(price));


            return new Purchase
            {
                UserId = userId,
                SongId = songId,
                Price = price,
                IdempotencyKey = idempotencyKey,
                CreatedAt = DateTime.UtcNow
            };
        }

    }
}
