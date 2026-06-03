using RhythmGame.Application.Auth;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Inventorys
{
    public class GetInventoryUseCase : IGetInventoryUseCase
    {
        private readonly IInventoryRepository _inventoryRepository;
        public GetInventoryUseCase(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public Task<IReadOnlyList<InventoryItemDto>> ExecuteAsync(long userId, CancellationToken ct = default)
        {
            return _inventoryRepository.GetByUserIdAsync(userId, ct);
        }
    }
}