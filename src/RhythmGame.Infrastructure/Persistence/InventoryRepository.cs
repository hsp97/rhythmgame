using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Inventorys;

namespace RhythmGame.Infrastructure.Persistence
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly RhythmGameDbContext _db;

        public InventoryRepository(RhythmGameDbContext db)
        {
            _db = db;
        }
        
        async Task<IReadOnlyList<InventoryItemDto>> IInventoryRepository.GetByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await (
                from inv in _db.Inventory
                join song in _db.Songs on inv.SongId equals song.Id
                where inv.UserId == userId
                orderby inv.AcquiredAt descending
                select new InventoryItemDto(
                    song.Id,
                    song.Title,
                    song.Rarity.ToString(),
                    song.IsPlayable,
                    inv.AcquiredAt
                    )
                ).ToListAsync(ct);

        }
    }
}