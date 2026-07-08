using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Auth;
using RhythmGame.Domain.Entities;
using System.Runtime.CompilerServices;

namespace RhythmGame.Infrastructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly RhythmGameDbContext _db;

        public UserRepository(RhythmGameDbContext db)
        {
            _db = db;
        }

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default)
        {
            return _db.Users.AnyAsync(u => u.Username == username, ct);
        }

        public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        {

            return _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
        }

        public Task<User?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public void Add(User user)
        {
            _db.Users.Add(user);
        }

        public void AddWallet(Wallet wallet)
        {
            _db.Wallets.Add(wallet);
        }

        public void AddPityCounter(PityCounter pityCounter)
        {
            _db.PityCounters.Add(pityCounter);
        }

        public Task<User?> GetByGoogleSubAsync(string googleSub, CancellationToken ct = default)
        {
            return _db.Users.FirstOrDefaultAsync(u => u.GoogleSub == googleSub, ct);
        }

        public async Task<Dictionary<long, string>> GetUsernamesByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken ct = default)
        {
            return await _db.Users
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Username, ct);   // key=id, value=
        }

        public async Task<Dictionary<long, string?>> GetDisplayNamesByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken ct = default)
        {
            return await _db.Users
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.DisplayName, ct);
        }
    }
}