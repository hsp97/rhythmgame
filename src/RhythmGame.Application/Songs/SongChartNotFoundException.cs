using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Songs;

// 곡은 있지만 요청한 키모드 × 난이도 조합의 채보가 없을 때
public class SongChartNotFoundException : Exception
{
    public int SongId { get; }
    public int KeyMode { get; }
    public SongDifficulty Difficulty { get; }

    public SongChartNotFoundException(int songId, int keyMode, SongDifficulty difficulty)
        : base($"Chart not found. song={songId}, keyMode={keyMode}, difficulty={difficulty}")
    {
        SongId = songId;
        KeyMode = keyMode;
        Difficulty = difficulty;
    }
}