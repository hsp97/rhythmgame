using Microsoft.EntityFrameworkCore;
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

        public async Task<Wallet?> GetByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId, ct);
        }

        public async Task<PityCounter?> GetPityByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await _db.PityCounters.FirstOrDefaultAsync(p => p.UserId == userId, ct);
        }

        public void AddCoinGrant(CoinGrant grant)
        {
            _db.CoinGrants.Add(grant);
        }
    }
}