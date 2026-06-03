using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Inventorys
{
    public record InventoryItemDto(
        int SongId,
        string Title,
        string Rarity,
        bool IsPlayable,
        DateTime AcquiredAt
        );
}