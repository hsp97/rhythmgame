using RhythmGame.Domain.Entities;
using System;

namespace RhythmGame.Application.Auth
{
    public interface IUserRepository
    {
        Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default);

        Task AddAsync(User user, CancellationToken ct = default);

        Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);

        Task SaveChangesAsync(CancellationToken ct);

        Task<User?> GetByIdAsync(long id, CancellationToken ct = default);
    }
}
