using RhythmGame.Application.Common;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;

namespace RhythmGame.Application.Gacha
{
    public class PullGachaUseCase
    {
        private readonly IGachaRepository _gachaRepository;
        private readonly IWalletRepository _walletRepository;
        private readonly GachaRoller _roller;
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
                var w = await _walletRepository.GetByUserIdAsync(userId, ct) ?? throw new InvalidOperationException("지갑 없음");
                var p = await _walletRepository.GetPityByUserIdAsync(userId, ct) ?? throw new InvalidOperationException("천장없음");

                return new GachaDto(existing.SongId,
                                    rarity,
                                    w.Balance,
                                    p.Points);
            }

            // 미보유 곡만 후보로. 다 모았으면 코인을 쓰기 전에 끝낸다
            var candidates = await _gachaRepository.GetUnownedCandidatesAsync(userId, ct);
            if (candidates.Count == 0)
                throw new GachaPoolEmptyException();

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

                // 서버 난수로 등급 → 곡 추첨
                var picked = _roller.Pick(candidates);
                _gachaRepository.AddInventory(Inventory.Create(userId, picked.SongId));

                // 천장 +1
                pity.Accumulate();

                // 이력 기록
                var pull = GachaPull.Create(userId, picked.SongId, GachaConst.PullCost, idempotencyKey);
                _gachaRepository.AddGachaPull(pull);

                // 저장 + 커밋. 
                // 동시 차감이면 version 충돌 => savechanges가 예외 => catch에서 롤백
                await _uow.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                return new GachaDto(picked.SongId, picked.Rarity, wallet.Balance, pity.Points);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}