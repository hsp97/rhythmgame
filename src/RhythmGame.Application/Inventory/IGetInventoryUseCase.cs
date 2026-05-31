namespace RhythmGame.Application.Inventory
{
    public interface IGetInventoryUseCase
    {
        Task<IReadOnlyList<InventoryItemDto>> ExecuteAsync(long userId, CancellationToken ct = default);
    }
}