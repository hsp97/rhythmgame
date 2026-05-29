namespace RhythmGame.Application.Wallets
{
    public interface IGetWalletsUseCase
    {
        Task<WalletDto> ExecuteAsync(long userId, CancellationToken ct = default);
    }
}