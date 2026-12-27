using RhythmGame.Domain.Entities;

namespace RhythmGame.Domain.Gacha
{
    // 뽑기 후보 곡
    public record GachaCandidate(int SongId, SongRarity Rarity);
}
