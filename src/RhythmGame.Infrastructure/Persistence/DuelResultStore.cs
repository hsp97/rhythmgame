using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Pvp;

namespace RhythmGame.Infrastructure.Persistence;

// 기존 PostgreSQL 연결을 사용한다. 단일 INSERT와 경기 ID 기본 키로 재시도와 동시 저장을 처리한다.
public sealed class DuelResultStore(RhythmGameDbContext db) : IDuelResultStore
{
    public async Task<DuelResult> SaveAsync(DuelResult result, CancellationToken ct)
    {
        int inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO duel_results (match_id, host_id, guest_id, song_id, winner, reason, ended_at, players)
            VALUES ({result.Match}, {result.HostId}, {result.GuestId}, {result.SongId}, {result.Winner},
                    {result.Reason}, {result.EndedAt}, {result.Players})
            ON CONFLICT (match_id) DO NOTHING
            """, ct);
        if (inserted == 1)
        {
            return result;
        }
        return await FindAsync(result.Match, result.HostId, ct)
            ?? throw new InvalidOperationException("대전 기록을 확인할 수 없습니다.");
    }

    // 조회 단계에서 로그인 계정이 실제 참가자인지 제한한다.
    public Task<DuelResult?> FindAsync(string match, long userId, CancellationToken ct)
    {
        return db.Database.SqlQuery<DuelResult>($"""
            SELECT match_id AS "Match", host_id AS "HostId", guest_id AS "GuestId",
                   song_id AS "SongId", winner AS "Winner", reason AS "Reason",
                   ended_at AS "EndedAt", players AS "Players"
            FROM duel_results
            WHERE match_id = {match} AND (host_id = {userId} OR guest_id = {userId})
            """).SingleOrDefaultAsync(ct);
    }
}
