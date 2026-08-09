using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Ranking
{
    // 랭킹 (유저, 등수, 점수)
    public record RankingEntry(long UserId, long Rank, int Score);
    public interface IRankingService
    {
        // 점수 갱신
        Task UpdateScoreAsync(int songId, int keyMode, SongDifficulty difficulty, long userId, int score);

        // 상위 count 이름
        Task<IReadOnlyList<RankingEntry>> GetTopAsync(int songId, int keyMode, SongDifficulty difficulty, int count);

        // 유저 등수
        Task<RankingEntry?> GetUserRankAsync(int songId, int keyMode, SongDifficulty difficulty, long userId);


    }
}
