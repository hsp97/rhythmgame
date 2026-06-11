
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Gacha
{
    public class GetPityStatusUseCase
    {
        private readonly IWalletRepository _walletRepository;

        public GetPityStatusUseCase(
            IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public async Task<PityStatusDto> ExecuteAsync(long userId, int songId, CancellationToken ct = default)
        {
            var pity = await _walletRepository.GetPityByUserIdAsync(userId, ct) ?? throw new InvalidOperationException($"유저를 찾을수 없음 : {userId}.");
            
            return new PityStatusDto(pity.Points, PityCounter.RequiredPoints, pity.CanExchange());
        }
    }

}
