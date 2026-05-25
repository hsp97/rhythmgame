using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Songs
{
    public record SongDto(
        int Id,
        string Title,
        decimal Bpm,
        int DurationMs,
        int NoteCount,
        string Rarity,      // enum을 문자열로 노출 ("R", "SR", "SSR")
        bool IsFree,
        bool IsPlayable
        );
}