namespace RhythmGame.Application.Inventorys
{
    public interface IGetInventoryUseCase
    {
        Task<IReadOnlyList<InventoryItemDto>> ExecuteAsync(long userId, CancellationToken ct = default);
    }
}