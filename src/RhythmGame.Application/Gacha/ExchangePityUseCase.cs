using RhythmGame.Application.Common;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Gacha
{
    public class ExchangePityUseCase
    {
        private readonly IWalletRepository _walletRepo;
        private readonly ISongRepository _songRepo;
        private readonly IGachaRepository _gachaRepo;   // 보유체크·인벤토리 추가 재사용
        private readonly IUnitOfWork _uow;

        public ExchangePityUseCase(
            IWalletRepository walletRepo,
            ISongRepository songRepo,
            IGachaRepository gachaRepo,
            IUnitOfWork uow)
        {
            _walletRepo = walletRepo;
            _songRepo = songRepo;
            _gachaRepo = gachaRepo;
            _uow = uow;
        }

        public async Task<ExchangePityDto> ExecuteAsync(long userId, int songId, CancellationToken ct = default)
        {
            // 천장 로드
            var pity = await _walletRepo.GetPityByUserIdAsync(userId, ct) ?? throw new InvalidOperationException("천장 없음");
            if (!pity.CanExchange())
            {
                throw new InsufficientCoinException(PityCounter.RequiredPoints, pity.Points);
            }

            // 유효성 확인
            if(!await _songRepo.ExistsAsync(songId, ct))
            {
                throw new SongNotFoundException(songId);
            }

            if (await _gachaRepo.OwnsSongAsync(userId, songId, ct))
            {
                throw new AlreadyOwnedException(songId);
            }

            await using var tx = await _uow.BeginTransactionAsync(ct);
            try
            {
                pity.Exchange();
                _gachaRepo.AddInventory(Inventory.Create(userId, songId));
                await _uow.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                return new ExchangePityDto(songId, pity.Points);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }

        }
    }

}
