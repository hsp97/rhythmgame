using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Wallets
{
    public interface IWalletRepository
    {
        // 유저의 지갑 조회. 없으면 null
        Task<Wallet?> GetByUserIdAsync(long userId, CancellationToken ct = default);

        // 유저의 천장 카운터 조회. 없으면 null
        Task<PityCounter?> GetPityByUserIdAsync(long userId, CancellationToken ct = default);
    }
}