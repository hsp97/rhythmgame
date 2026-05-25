namespace RhythmGame.Application.Wallets
{
    public interface IGetWalletsUseCase
    {
        Task<IReadOnlyList<WalletDto>> ExecuteAsync(CancellationToken ct = default);
    }
}