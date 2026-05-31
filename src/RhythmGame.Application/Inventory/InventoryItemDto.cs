using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Inventory
{
    public record InventoryItemDto(
        int SongId,
        string Title,
        string Rarity,
        bool IsPlayable,
        DateTime AcquiredAt
        );
}