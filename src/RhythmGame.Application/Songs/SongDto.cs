using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Songs
{
    // 곡 하나에 딸린 채보. 키모드 × 난이도 조합마다 한 개.
    public record SongChartDto(
        int KeyMode,        // 4 / 6
        string Difficulty,  // enum을 문자열로 노출 ("Easy", "Normal", "Hard")
        int Level,
        int NoteCount
        );

    public record SongDto(
        int Id,
        string Title,
        decimal Bpm,
        int DurationMs,
        string Rarity,      // enum을 문자열로 노출 ("R", "SR", "SSR")
        bool IsFree,
        bool IsPlayable,
        IReadOnlyList<SongChartDto> Charts  // 이 곡에 존재하는 채보만. 없는 조합은 아예 빠진다.
        );

}