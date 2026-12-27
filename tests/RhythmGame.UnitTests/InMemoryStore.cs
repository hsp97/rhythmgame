using RhythmGame.Application.Auth;
using RhythmGame.Application.Common;
using RhythmGame.Application.Gacha;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;

namespace RhythmGame.UnitTests;

// 유스케이스 테스트용 메모리 저장소
internal sealed class InMemoryStore : IUserRepository, IWalletRepository, IGachaRepository, IUnitOfWork
{
    public List<GachaCandidate> Pool { get; } = new();
    public List<User> Users { get; } = new();
    public List<Wallet> Wallets { get; } = new();
    public List<PityCounter> Pities { get; } = new();
    public List<Inventory> Inventories { get; } = new();
    public List<GachaPull> Pulls { get; } = new();
    public List<CoinGrant> Grants { get; } = new();
    public int Commits { get; private set; }

    // IUserRepository
    public void Add(User user) => Users.Add(user);
    public void AddWallet(Wallet wallet) => Wallets.Add(wallet);
    public void AddPityCounter(PityCounter pityCounter) => Pities.Add(pityCounter);
    public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default)
        => Task.FromResult(Users.Any(u => u.Username == username));
    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => Task.FromResult(Users.Find(u => u.Username == username));
    public Task<User?> GetByIdAsync(long id, CancellationToken ct = default)
        => Task.FromResult(Users.Find(u => u.Id == id));
    public Task<User?> GetByGoogleSubAsync(string googleSub, CancellationToken ct = default)
        => Task.FromResult(Users.Find(u => u.GoogleSub == googleSub));
    public Task<Dictionary<long, string>> GetUsernamesByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken ct = default)
        => throw new NotSupportedException();
    public Task<Dictionary<long, string?>> GetDisplayNamesByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken ct = default)
        => throw new NotSupportedException();

    // IWalletRepository
    public Task<Wallet?> GetByUserIdAsync(long userId, CancellationToken ct = default)
        => Task.FromResult(Wallets.Find(w => w.UserId == userId));
    public Task<PityCounter?> GetPityByUserIdAsync(long userId, CancellationToken ct = default)
        => Task.FromResult(Pities.Find(p => p.UserId == userId));
    public void AddCoinGrant(CoinGrant grant) => Grants.Add(grant);

    // IGachaRepository
    public void AddGachaPull(GachaPull pull) => Pulls.Add(pull);
    public void AddInventory(Inventory inventory) => Inventories.Add(inventory);
    public Task<GachaPull?> GetByIdempotencyKeyAsync(long userId, string key, CancellationToken ct = default)
        => Task.FromResult(Pulls.Find(p => p.UserId == userId && p.IdempotencyKey == key));
    public Task<bool> OwnsSongAsync(long userId, int songId, CancellationToken ct = default)
        => Task.FromResult(Owns(userId, songId));
    public Task<IReadOnlyList<GachaCandidate>> GetUnownedCandidatesAsync(long userId, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<GachaCandidate>>(Pool.Where(c => !Owns(userId, c.SongId)).ToList());
    public Task<SongRarity> GetRarityBySongIdAsync(int songId, CancellationToken ct = default)
        => Task.FromResult(Pool.First(c => c.SongId == songId).Rarity);
    public Task<IReadOnlyList<GachaHistoryItemDto>> GetHistoryAsync(long userId, CancellationToken ct = default)
        => throw new NotSupportedException();

    private bool Owns(long userId, int songId) => Inventories.Any(i => i.UserId == userId && i.SongId == songId);

    // IUnitOfWork
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    public Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default)
        => Task.FromResult<ITransaction>(new Transaction(this));

    private sealed class Transaction(InMemoryStore store) : ITransaction
    {
        public Task CommitAsync(CancellationToken ct = default) { store.Commits++; return Task.CompletedTask; }
        public Task RollbackAsync(CancellationToken ct = default) => Task.CompletedTask;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
