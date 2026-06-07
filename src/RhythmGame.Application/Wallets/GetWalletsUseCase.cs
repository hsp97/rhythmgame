using RhythmGame.Application.Auth;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Wallets
{
    public class GetWalletsUseCase : IGetWalletsUseCase
    {
        private readonly IWalletRepository _walletRepository;
        private readonly IUserRepository _userRepository;
        public GetWalletsUseCase(IWalletRepository walletRepository, IUserRepository userRepository) {
            _walletRepository = walletRepository;
            _userRepository = userRepository;
        }

        public async Task<WalletDto> ExecuteAsync(long userId, CancellationToken ct = default)
        {
            var wallet = await _walletRepository.GetByUserIdAsync(userId, ct)
                ?? throw new InvalidOperationException($"유저를 찾을수 없음 : {userId}.");

            var pity = await _walletRepository.GetPityByUserIdAsync(userId, ct)
                ?? throw new InvalidOperationException($"천장 값을 찾을수 없음 {userId}.");


            return new WalletDto(
                Balance: wallet.Balance,
                PityPoints: pity.Points,
                PityRequired: PityCounter.RequiredPoints
                );
        }

    }
}