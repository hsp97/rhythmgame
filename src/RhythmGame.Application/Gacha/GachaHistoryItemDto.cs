using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Gacha
{
    public record GachaHistoryItemDto(
        int SongId,
        string Title,
        SongRarity Rarity,
        bool WasDuplicate,
        int RefundedCoin,
        DateTime CreatedAt
    );
}