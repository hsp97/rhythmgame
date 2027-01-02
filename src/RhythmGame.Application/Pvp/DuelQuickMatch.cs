using System.Security.Cryptography;

namespace RhythmGame.Application.Pvp;

// 대기 순번은 상대가 거절해도 유지한다. 후보 곡은 플레이할 채보, 전체 목록은 상대 레일 확인에 쓴다.
internal sealed record DuelSearch(long Order, int Keys, string Difficulty,
    Dictionary<int, DuelChart> Picks, HashSet<string> Installed);

public sealed partial class DuelRooms
{
    private const int AcceptSeconds = 15;
    private readonly SortedDictionary<long, DuelSeat> _waiting = new();
    private long _nextOrder;

    // Enter에서 인증 계정의 권한과 로컬 설치 목록을 대조한 뒤에만 호출한다.
    private void BeginSearch(DuelSeat seat, DuelCommand cmd)
    {
        if (cmd.Keys is not (4 or 6) || cmd.Difficulty is not ("Easy" or "Normal" or "Hard"))
        {
            throw new InvalidOperationException("키 수와 난이도를 확인하세요.");
        }
        var picks = seat.Local.Where(c => c.Keys == cmd.Keys && c.Difficulty == cmd.Difficulty)
            .ToDictionary(c => c.SongId);
        if (picks.Count == 0)
        {
            throw new InvalidOperationException("선택한 조건으로 플레이할 수 있는 곡이 없습니다.");
        }

        seat.Search = new DuelSearch(++_nextOrder, cmd.Keys, cmd.Difficulty, picks,
            seat.Local.Select(c => c.Id).ToHashSet());
        _active.Add(seat.UserId);
        seat.Link!.Seat = seat;
        FindOpponent(seat, null);
    }

    // 개인 조건에 맞는 공통 곡 중 양쪽 기기에서 두 레일을 모두 그릴 수 있는 곡만 남긴다.
    private static int[] CommonSongs(DuelSearch a, DuelSearch b)
    {
        var songs = new List<int>();
        foreach (var (songId, chart) in a.Picks)
        {
            if (b.Picks.TryGetValue(songId, out var other) &&
                a.Installed.Contains(other.Id) && b.Installed.Contains(chart.Id))
            {
                songs.Add(songId);
            }
        }
        return songs.ToArray();
    }

    // 같은 방 잠금 안에서 가장 오래 기다린 호환 상대를 꺼내 한 쌍만 예약한다.
    private void FindOpponent(DuelSeat seat, string? reason)
    {
        var search = seat.Search!;
        foreach (var waiting in _waiting.Values)
        {
            var candidate = waiting.Search!;
            var songs = CommonSongs(search, candidate);
            if (songs.Length == 0)
            {
                continue;
            }
            _waiting.Remove(candidate.Order);
            var first = candidate.Order < search.Order ? waiting : seat;
            var second = first == waiting ? seat : waiting;
            var room = CreateRoom(first);
            AddGuest(room, second);
            room.Phase = "offer";
            room.Match = Guid.NewGuid().ToString("N");
            room.Song = songs[RandomNumberGenerator.GetInt32(songs.Length)];
            room.Deadline = Now + AcceptSeconds;
            foreach (var player in room.Players)
            {
                player.Stats = new DuelScore(player.Search!.Picks[room.Song]);
            }
            room.Broadcast(offerSeconds: AcceptSeconds);
            return;
        }

        // 대기 중에는 상대 정보나 다른 사람의 대기 순번을 보내지 않는다.
        _waiting.Add(search.Order, seat);
        seat.Link!.Send(new { type = "state", phase = "searching", search.Keys, search.Difficulty, reason });
    }

    // 제안마다 다른 ID를 써서 이전 상대에게 보낸 수락이 다음 제안에 적용되지 않게 한다.
    private void HandleSearch(DuelSeat seat, DuelCommand cmd)
    {
        if (cmd.Type == "leave")
        {
            Withdraw(seat);
            return;
        }
        if (cmd.Type != "accept")
        {
            throw new InvalidOperationException("매칭 중에는 조건을 바꿀 수 없습니다.");
        }
        if (seat.Room is not { Phase: "offer" } room || cmd.Match != room.Match ||
            cmd.Revision != room.Revision || !CheckTimers(room) || seat.Ready)
        {
            return;
        }
        seat.Ready = true;
        if (room.Players.All(p => p.Ready))
        {
            foreach (var player in room.Players)
            {
                player.Search = null;
            }
            StartLoading(room);
            room.Broadcast();
            return;
        }
        room.Broadcast(offerSeconds: Math.Max(0, room.Deadline - Now));
    }

    // 명시적 취소와 소켓 종료 모두 해당 계정을 즉시 해제한다. 상대는 기존 순번으로 다시 찾는다.
    private void Withdraw(DuelSeat seat)
    {
        var room = seat.Room;
        if (room == null)
        {
            _waiting.Remove(seat.Search!.Order);
            Release(seat);
            return;
        }
        _rooms.Remove(room.Code);
        var other = room.Players.First(p => p != seat);
        Release(seat);
        if (Now >= room.Deadline && !other.Ready)
        {
            EndSearch(other);
            return;
        }
        SearchAgain(other, "상대가 매칭을 취소해 다시 찾고 있습니다.");
    }

    // 제한 시간까지 수락하지 않은 사람만 대기열에서 제외한다. 시작 전이므로 경기 결과는 없다.
    private void ExpireOffer(DuelRoom room)
    {
        _rooms.Remove(room.Code);
        foreach (var player in room.Players)
        {
            if (player.Ready)
            {
                SearchAgain(player, "상대가 시간 내에 수락하지 않아 다시 찾고 있습니다.");
            }
            else
            {
                EndSearch(player);
            }
        }
    }

    // 이전 상대의 준비 표시와 경기 정보를 지운 후 다른 대기자와 바로 매칭을 시도한다.
    private void SearchAgain(DuelSeat seat, string reason)
    {
        seat.Room = null;
        seat.Reset();
        FindOpponent(seat, reason);
    }

    private void EndSearch(DuelSeat seat)
    {
        seat.Link?.Send(new { type = "closed", reason = "수락 시간이 지나 매칭을 종료했습니다." });
        Release(seat);
    }
}
