using RhythmGame.Application.Common;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;

namespace RhythmGame.Application.Gacha
{
    public class PullGachaUseCase
    {
        private IGachaRepository _gachaRepository;
        private IWalletRepository _walletRepository;
        private GachaRoller _roller;
        private readonly IUnitOfWork _uow;

        public PullGachaUseCase(IGachaRepository gachaRepository, IWalletRepository walletRepository, GachaRoller roller, IUnitOfWork uow)
        {
            _gachaRepository = gachaRepository;
            _walletRepository = walletRepository;
            _roller = roller;
            _uow = uow;
        }
      
        public async Task<GachaDto> ExecuteAsync(long userId, string idempotencyKey, CancellationToken ct = default)
        {
            var existing = await _gachaRepository.GetByIdempotencyKeyAsync(userId, idempotencyKey, ct);

            // (멱등성)기존에 뽑은거 있으면 그거 리턴
            if(existing is not null)
            {
                var rarity = await _gachaRepository.GetRarityBySongIdAsync(existing.SongId, ct);
                var w = await _walletRepository.GetByUserIdAsync(userId, ct) ?? throw new InvalidOperationException("Wallet not found.");
                var p = await _walletRepository.GetPityByUserIdAsync(userId, ct) ?? throw new InvalidOperationException("Pity counter not found.");

                return new GachaDto(existing.SongId,
                                    rarity,
                                    existing.WasDuplicate,
                                    existing.RefundedCoin,
                                    w!.Balance,
                                    p!.Points);
            }

            // 지갑 로드, 잔액 사전 체크 
            var wallet = await _walletRepository.GetByUserIdAsync(userId, ct)
                ?? throw new InvalidOperationException("지갑없음");
            if (wallet.Balance < GachaConst.PullCost)
                throw new InsufficientCoinException(GachaConst.PullCost, wallet.Balance);

            var pity = await _walletRepository.GetPityByUserIdAsync(userId, ct)
                ?? throw new InvalidOperationException("천장없음");

            await using var tx = await _uow.BeginTransactionAsync(ct);
            try
            {
                // 코인 차감
                wallet.Debit(GachaConst.PullCost);

                // 서버 난수
                var rarity = _roller.RollRarity();

                // 해당 등급에서 랜덤 1곡
                var songIds = await _gachaRepository.GetSongIdsByRarityAsync(rarity, ct);

                // 빈 등급이면 곡 있는 등급으로 폴백 (rarity도 바꿔서 환불/DTO 일치)
                if (songIds.Count == 0)
                {
                    foreach (var fb in new[] { SongRarity.SSR, SongRarity.SR, SongRarity.R })
                    {
                        var alt = await _gachaRepository.GetSongIdsByRarityAsync(fb, ct);
                        if (alt.Count > 0) { rarity = fb; songIds = alt; break; }
                    }
                    if (songIds.Count == 0)
                        throw new GachaPoolEmptyException();
                }

                var songId = _roller.PickSongId(songIds);

                // 보유 여부 체크
                var wasDuplicate = await _gachaRepository.OwnsSongAsync(userId, songId, ct);
                var refunded = 0;
                if (wasDuplicate)
                {
                    // dictionary 형태 조회
                    refunded = GachaConst.DuplicateRefund[rarity];
                    wallet.Credit(refunded);
                }
                else
                {
                    _gachaRepository.AddInventory(Inventory.Create(userId, songId));
                }

                // 천장 +1
                pity.Accumulate();

                // 이력 기록
                var pull = GachaPull.Create(userId, songId, GachaConst.PullCost, wasDuplicate, refunded, idempotencyKey);
                _gachaRepository.AddGachaPull(pull);

                // 저장 + 커밋. 
                // 동시 차감이면 version 충돌 => savechanges가 예외 => catch에서 롤백
                await _uow.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                return new GachaDto(songId, rarity, wasDuplicate, refunded, wallet.Balance, pity.Points);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}