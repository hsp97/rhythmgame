using System.Text.Json;

namespace RhythmGame.Application.Pvp;

// 판정 로그나 복귀 키는 저장하지 않는다. 양쪽의 채보와 최종 점수만 JSON으로 고정한다.
public sealed record DuelResult(string Match, long HostId, long GuestId, int SongId, int Winner,
    string Reason, DateTimeOffset EndedAt, string Players)
{
    // 기존 방이 사라진 뒤에는 본인 좌석의 읽기 전용 결과만 복원한다.
    public object? Restore(long userId)
    {
        if (userId != HostId && userId != GuestId)
        {
            return null;
        }
        return new
        {
            type = "state", phase = "result", archived = true, Match, SongId, Winner, Reason,
            seat = userId == HostId ? 1 : 2, players = JsonSerializer.Deserialize<JsonElement>(Players)
        };
    }
}

public interface IDuelResultStore
{
    // 같은 경기의 재시도는 최초에 기록한 결과를 그대로 돌려준다.
    Task<DuelResult> SaveAsync(DuelResult result, CancellationToken ct);
    Task<DuelResult?> FindAsync(string match, long userId, CancellationToken ct);
}

public sealed partial class DuelRooms
{
    // 승패를 동결한 뒤 DB 저장이 확인되어야만 결과와 재대결을 공개한다.
    private void Finish(DuelRoom room, string reason, int winner)
    {
        if (room.Phase != "playing")
        {
            return;
        }
        var players = room.Players;
        string snapshot = JsonSerializer.Serialize(players.Select(p => new
        {
            p.Name, p.Stats, p.Speed, p.SyncMs, left = true
        }), JsonSerializerOptions.Web);
        room.Pending = new DuelResult(room.Match!, players[0].UserId, players[1].UserId,
            room.Song, winner, reason, clock.GetUtcNow(), snapshot);
        room.Phase = "saving";
        room.Deadline = 0;
    }

    // 불변 스냅샷을 복사해 DB 응답을 기다리는 동안 다른 방의 판정을 막지 않는다.
    public DuelResult[] PendingResults()
    {
        lock (_gate)
        {
            return _rooms.Values.Select(r => r.Pending).OfType<DuelResult>().ToArray();
        }
    }

    public void Commit(DuelResult saved)
    {
        lock (_gate)
        {
            var room = _rooms.Values.FirstOrDefault(r => r.Pending?.Match == saved.Match);
            if (room?.Pending is not { } pending)
            {
                return;
            }
            // DB 쓰기 성공 후 응답만 유실된 경우에도 같은 결과인지 확인한다.
            if (pending with { EndedAt = saved.EndedAt } != saved)
            {
                throw new InvalidOperationException("저장된 대전 결과가 일치하지 않습니다.");
            }
            room.Pending = null;
            room.Winner = saved.Winner;
            room.Reason = saved.Reason;
            room.Phase = "result";
            Cleanup(room);
        }
    }
}
