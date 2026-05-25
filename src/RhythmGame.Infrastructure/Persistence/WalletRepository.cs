using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Infrastructure.Persistence
{
    public class WalletRepository : IWalletRepository
    {
        private readonly RhythmGameDbContext _db;

        public WalletRepository(RhythmGameDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Song>> GetWalletsAsync(CancellationToken ct = default)
        {
            return await _db.Songs.OrderBy(s => s.Id).ToListAsync(ct);
        }

        public Task<IReadOnlyList<Wallet>> GetWalletsAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}