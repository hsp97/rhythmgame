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

        public async Task AddAsync(User user, CancellationToken ct)
        {
            _db.Users.Add(user);

            // Add, Update, Remove 후 SaveChangesAsync로 실제 db 반영
            await _db.SaveChangesAsync(ct);
        }

        public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        {

            return _db.Users.FirstOrDefaultAsync(u=>u.Username == username, ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }

        public Task<User?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        }
    }
}