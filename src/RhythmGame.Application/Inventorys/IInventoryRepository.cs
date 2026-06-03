using RhythmGame.Application.Inventorys;

namespace RhythmGame.Application.Inventorys;

public interface IInventoryRepository
{
    /// <summary>유저의 보유 곡 목록 (곡 정보 조인).</summary>
    Task<IReadOnlyList<InventoryItemDto>> GetByUserIdAsync(long userId, CancellationToken ct = default);
}