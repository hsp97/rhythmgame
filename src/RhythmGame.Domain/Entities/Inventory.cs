using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Domain.Entities
{
    public class Inventory
    {
        public long UserId { get; private set; }

        public int SongId { get; private set; }

        public DateTime AcquiredAt { get; private set; }
        
        private Inventory() { }

        public static Inventory Create(
            long userId,
            int songId
            )
        {
            return new Inventory
            {
                UserId = userId,
                SongId = songId,
                AcquiredAt = DateTime.UtcNow
            };
        }

    }
}
