using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Wallets
{
    public interface IWalletRepository
    {
        Task<IReadOnlyList<Wallet>> GetWalletsAsync(CancellationToken ct = default);
    }
}