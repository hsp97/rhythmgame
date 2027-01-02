using System.Security.Cryptography;
using System.Threading.Channels;

namespace RhythmGame.Application.Pvp;

// 사용자 ID와 소유권은 인증한 연결에서만 가져온다. 클라이언트는 로컬에 있는 채보 ID만 제시한다.
public sealed record DuelCommand(string Type, string? Code = null, string[]? Available = null,
    int SongId = 0, string? ChartId = null, int Revision = 0, string? Match = null,
    bool Ready = false, int Notes = 0, string? Media = null, string? ChartHash = null,
    int Offset = 0, DuelEvent[]? Events = null, string? RivalHash = null,
    int SyncMs = 0, float Speed = 8, string? Ticket = null, int Seen = 0, int? EventOffset = null,
    int Keys = 0, string? Difficulty = null);

// Note는 개인 채보를 시각순으로 정렬한 번호다. AtMs는 싱크 보정 전 공통 음원 기준 시각이다.
public readonly record struct DuelEvent(int Note, char Grade, int AtMs);

public sealed class DuelPeer(long userId, string name, IReadOnlyList<DuelChart> allowed)
{
    public long UserId { get; } = userId;
    public string Name { get; } = name;
    public IReadOnlyList<DuelChart> Allowed { get; } = allowed;
    internal DuelSeat? Seat;
    internal bool Retired;
    // 방 잠금 안에서는 메시지만 큐에 넣는다. 느린 연결의 실제 전송은 별도 작업이 담당한다.
    private readonly Channel<object> _outbox = Channel.CreateBounded<object>(64);
    public ChannelReader<object> Messages => _outbox.Reader;

    // 복귀 가능한 방이 없다면 보존된 최종 기록만 읽거나 취소 사유를 알린다.
    public void ReplyWithArchive(DuelResult? result)
    {
        Send(result?.Restore(UserId) ?? new { type = "closed", reason = "기록을 찾을 수 없습니다. 잠시 후 다시 확인하세요." });
    }

    internal void Send(object message)
    {
        if (!_outbox.Writer.TryWrite(message))
        {
            _outbox.Writer.TryComplete();
        }
    }

    // 교체된 소켓의 수신 루프도 종료한다. 뒤늦은 finally는 새 좌석을 끊을 수 없다.
    internal void Retire()
    {
        Retired = true;
        Seat = null;
        _outbox.Writer.TryComplete();
    }
}

// 소켓을 교체해도 점수, 홀드, 이벤트 기록은 좌석에 남는다.
internal sealed class DuelSeat(DuelPeer connection, DuelChart[] local)
{
    internal readonly long UserId = connection.UserId;
    internal readonly string Name = connection.Name;
    internal readonly DuelChart[] Local = local;
    internal DuelPeer? Link = connection;
    internal double Until;
    internal string Ticket = Guid.NewGuid().ToString("N");
    internal readonly List<DuelEvent> History = [];
    internal DuelRoom? Room;
    internal DuelSearch? Search;
    internal DuelScore? Stats;
    internal bool Ready, Ack, Rematch, Left;
    internal string? Media, ChartHash, RivalHash;
    internal float Speed;
    internal int SyncMs;
    internal readonly HashSet<int> Holding = [];
    internal readonly HashSet<int> Judged = [];

    internal void Reset()
    {
        Stats = null;
        Ready = Ack = Rematch = false;
        Media = ChartHash = RivalHash = null;
        Speed = SyncMs = 0;
        Ticket = Guid.NewGuid().ToString("N");
        History.Clear();
        Holding.Clear();
        Judged.Clear();
    }
}

internal sealed class DuelRoom(string code, DuelSeat host)
{
    internal readonly string Code = code;
    internal readonly List<DuelSeat> Players = [host];
    internal int[] Songs = [];
    internal int Song, Revision, Winner;
    internal string Phase = "lobby";
    internal string? Match;
    internal double Start, Deadline;
    internal DuelResult? Pending;
    internal string? Reason;

    // 송신 시점이 늦어져도 이전 판의 스냅샷이 바뀌지 않도록 값과 불변 점수 객체만 담는다.
    internal void Broadcast(DuelSeat? performer = null, DuelEvent[]? events = null, DuelSeat? only = null,
        double offerSeconds = 0)
    {
        var players = Players.Select(p => new
        {
            p.Name, p.Ready, p.Rematch, p.Left, p.Until, p.Stats, p.Speed, p.SyncMs, loaded = p.Media != null
        }).ToArray();
        foreach (var peer in Players)
        {
            if (peer.Link == null || (only != null && only != peer))
            {
                continue;
            }
            var choices = Array.Empty<DuelChart>();
            if (Phase == "lobby")
            {
                choices = peer.Local.Where(c => c.SongId == Song).ToArray();
            }
            peer.Link.Send(new
            {
                type = "state", Code, Phase, Revision, Match, Start, Winner, songId = Song,
                // 개인 복귀 키와 서버 수락 위치는 해당 참가자에게만 전달한다.
                Reason, peer.Ticket, accepted = peer.History.Count, offerSeconds,
                seat = Players.IndexOf(peer) + 1, players, choices,
                // 연주 이벤트는 해당 판의 상대에게만 이번 갱신에서 한 번 전달한다.
                events = peer == performer ? null : events,
                songs = Phase == "lobby" ? Songs : Array.Empty<int>()
            });
        }
    }
}

// 단일 API 인스턴스에서만 유지하는 친선 방이다. DB에 싱글 세션이나 보상을 생성하지 않는다.
public sealed partial class DuelRooms(TimeProvider clock)
{
    private readonly object _gate = new();
    private readonly Dictionary<string, DuelRoom> _rooms = new();
    private readonly HashSet<long> _active = new();
    private double Now => (double)clock.GetTimestamp() / clock.TimestampFrequency;

    public void Handle(DuelPeer connection, DuelCommand cmd)
    {
        lock (_gate)
        {
            try
            {
                if (connection.Retired)
                {
                    return;
                }
                if (cmd.Type == "heartbeat")
                {
                    connection.Send(new { type = "heartbeat" });
                    return;
                }
                if (cmd.Type == "ping")
                {
                    connection.Send(new { type = "pong", now = Now });
                    return;
                }
                if (cmd.Type is "create" or "join" or "queue")
                {
                    Enter(connection, cmd);
                    return;
                }
                var peer = connection.Seat ?? throw new InvalidOperationException("연결된 좌석이 없습니다.");
                // 대기와 수락 단계에서는 코드 방의 선곡·준비 명령을 허용하지 않는다.
                if (peer.Search != null)
                {
                    HandleSearch(peer, cmd);
                    return;
                }
                if (cmd.Type == "accept")
                {
                    // 양쪽 수락 직후 늦게 도착한 중복 클릭은 로딩을 중단하지 않는다.
                    return;
                }
                var room = peer.Room ?? throw new InvalidOperationException("참가한 방이 없습니다.");
                // 채보를 바꾼 뒤 도착한 준비 요청과 이전 판의 판정을 모두 차단한다.
                if (cmd.Revision != room.Revision || cmd.Match != room.Match)
                {
                    throw new InvalidOperationException("방 상태가 변경되었습니다. 다시 확인해 주세요.");
                }
                if (!CheckTimers(room))
                {
                    return;
                }
                if (cmd.Type == "leave")
                {
                    Leave(connection);
                    return;
                }
                // 저장 중이거나 확정된 경기에 뒤늦은 판정·기권이 와도 기존 결과만 다시 보낸다.
                if ((room.Phase is "saving" or "result" && cmd.Type is "judge" or "forfeit") ||
                    (cmd.Type == "judge" && IsRetry(peer, cmd)))
                {
                    room.Broadcast(only: peer);
                    return;
                }
                Advance(room, peer, cmd);
                room.Broadcast(peer, cmd.Type == "judge" ? cmd.Events : null);
            }
            catch (InvalidOperationException e)
            {
                connection.Send(new { type = "error", reason = e.Message });
            }
        }
    }

    private void Enter(DuelPeer connection, DuelCommand cmd)
    {
        if (_active.Contains(connection.UserId) || connection.Seat != null)
        {
            throw new InvalidOperationException("이미 참여 중인 계정입니다.");
        }

        // 무료·보유·플레이 가능 여부를 통과한 서버 목록과 로컬 목록의 교집합만 허용한다.
        var local = new HashSet<string>(cmd.Available ?? []);
        var peer = new DuelSeat(connection, connection.Allowed.Where(c => local.Contains(c.Id) && c.Notes > 0).ToArray());
        if (peer.Local.Length == 0)
        {
            throw new InvalidOperationException("플레이 가능한 채보가 없습니다.");
        }

        if (cmd.Type == "queue")
        {
            BeginSearch(peer, cmd);
            return;
        }

        DuelRoom room;
        if (cmd.Type == "create")
        {
            room = CreateRoom(peer);
        }
        else
        {
            if (!_rooms.TryGetValue(cmd.Code ?? "", out var found) || found.Players.Count != 1)
            {
                throw new InvalidOperationException("방이 없거나 이미 가득 찼습니다.");
            }
            room = found;
            AddGuest(room, peer);
        }
        _active.Add(peer.UserId);
        connection.Seat = peer;
        room.Broadcast();
    }

    // 코드 방과 빠른 매칭은 같은 방 목록과 경기 처리 경로를 사용한다.
    private DuelRoom CreateRoom(DuelSeat host)
    {
        string code;
        do
        {
            code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }
        while (_rooms.ContainsKey(code));
        var room = new DuelRoom(code, host);
        _rooms.Add(code, room);
        host.Room = room;
        return room;
    }

    // 곡 ID만 교차 비교한다. 재대결 시에도 각자 다른 키 수와 난이도를 고를 수 있다.
    private static void AddGuest(DuelRoom room, DuelSeat guest)
    {
        guest.Room = room;
        room.Players.Add(guest);
        room.Songs = room.Players[0].Local.Select(c => c.SongId)
            .Intersect(guest.Local.Select(c => c.SongId)).Order().ToArray();
        room.Revision++;
    }

    // 빠른 매칭은 제안 시 발급한 ID를 유지하고 코드 방은 준비 완료 시 새 ID를 발급한다.
    private void StartLoading(DuelRoom room)
    {
        room.Phase = "loading";
        room.Match ??= Guid.NewGuid().ToString("N");
        room.Deadline = Now + 45;
    }

    private void Advance(DuelRoom room, DuelSeat peer, DuelCommand cmd)
    {
        var players = room.Players;
        switch (cmd.Type)
        {
            case "song" when room.Phase == "lobby" && peer == players[0] && room.Songs.Contains(cmd.SongId):
            {
                room.Song = cmd.SongId;
                room.Revision++;
                foreach (var p in players)
                {
                    p.Reset();
                }
                break;
            }
            case "chart" when room.Phase == "lobby" && room.Song != 0:
            {
                var chart = peer.Local.FirstOrDefault(c => c.SongId == room.Song && c.Id == cmd.ChartId)
                    ?? throw new InvalidOperationException("선택할 수 없는 채보입니다.");
                peer.Stats = new DuelScore(chart);
                room.Revision++;
                foreach (var p in players)
                {
                    p.Ready = false;
                }
                break;
            }
            case "ready" when room.Phase == "lobby" && peer.Stats != null:
            {
                peer.Ready = cmd.Ready;
                if (players.Count == 2 && players.All(p => p.Ready))
                {
                    StartLoading(room);
                }
                break;
            }
            case "loaded" when room.Phase == "loading" && peer.Media == null:
            {
                if (cmd.Notes != peer.Stats!.Chart.Notes || string.IsNullOrEmpty(cmd.Media) ||
                    string.IsNullOrEmpty(cmd.ChartHash) || string.IsNullOrEmpty(cmd.RivalHash) ||
                    cmd.SyncMs is < -300 or > 300 || !float.IsFinite(cmd.Speed) || cmd.Speed is < 2 or > 20)
                {
                    Close(room, "채보 정보가 서버 버전과 다릅니다.");
                    return;
                }
                peer.Media = cmd.Media;
                peer.ChartHash = cmd.ChartHash;
                peer.RivalHash = cmd.RivalHash;
                peer.Speed = cmd.Speed;
                peer.SyncMs = cmd.SyncMs;
                if (players.All(p => p.Media != null))
                {
                    // 한쪽의 연주용 파일과 상대가 관전용으로 읽은 파일을 양방향으로 대조한다.
                    bool sameChart = players[0].Stats!.Chart.Id == players[1].Stats!.Chart.Id;
                    if (players[0].Media != players[1].Media ||
                        players[0].ChartHash != players[1].RivalHash ||
                        players[1].ChartHash != players[0].RivalHash ||
                        (sameChart && players[0].ChartHash != players[1].ChartHash))
                    {
                        Close(room, "두 기기의 음원 또는 채보 버전이 다릅니다.");
                        return;
                    }
                    room.Phase = "scheduled";
                    room.Start = Now + 6;
                    room.Deadline = room.Start - 1;
                }
                break;
            }
            case "ack" when room.Phase == "scheduled":
            {
                peer.Ack = true;
                if (players.All(p => p.Ack))
                {
                    room.Phase = "playing";
                    room.Deadline = room.Start + peer.Stats!.Chart.DurationMs / 1000.0 + 30;
                }
                break;
            }
            case "forfeit" when room.Phase == "playing" && Now >= room.Start && !peer.Stats!.Done:
            {
                Finish(room, "forfeit", 2 - players.IndexOf(peer));
                break;
            }
            case "judge" when room.Phase == "playing" && Now >= room.Start - 0.5:
            {
                ApplyEvents(peer, cmd);
                // 탈락한 플레이어만 Done이 된다. 상대의 마지막 판정까지 방과 중계를 유지한다.
                if (players.All(p => p.Stats!.Done))
                {
                    Finish(room, "finished", DuelScore.Winner(players[0].Stats!, players[1].Stats!));
                }
                break;
            }
            case "rematch" when room.Phase == "result" && players.All(p => p.Link != null):
            {
                peer.Rematch = true;
                if (players.All(p => p.Rematch))
                {
                    room.Phase = "lobby";
                    room.Match = null;
                    room.Reason = null;
                    room.Song = room.Winner = 0;
                    room.Start = 0;
                    room.Revision++;
                    foreach (var p in players)
                    {
                        p.Reset();
                    }
                }
                break;
            }
            default:
                throw new InvalidOperationException("현재 단계에서 처리할 수 없는 요청입니다.");
        }
    }

    // 롱노트 머리(H)는 시각 효과만 전송한다. 동시타·홀드 때문에 최종 판정 순서는 노트 번호와 다를 수 있다.
    private static void ApplyEvents(DuelSeat peer, DuelCommand cmd)
    {
        var score = peer.Stats!;
        if (score.Done || cmd.Offset != score.Count || cmd.Events is not { Length: > 0 and <= 256 } events)
        {
            throw new InvalidOperationException("판정 순서 또는 개수가 맞지 않습니다.");
        }

        // 묶음 내부의 중복도 검사한다. 전체가 유효한 경우에만 참가자의 누적 기록을 바꾼다.
        var heads = new HashSet<int>();
        var finals = new HashSet<int>();
        var grades = new System.Text.StringBuilder(events.Length);
        foreach (var item in events)
        {
            if (item.Note < 0 || item.Note >= score.Chart.Notes || item.AtMs < -500 ||
                item.AtMs > score.Chart.DurationMs + 30000L || peer.Judged.Contains(item.Note) ||
                finals.Contains(item.Note))
            {
                throw new InvalidOperationException("유효하지 않은 노트 판정입니다.");
            }
            if (item.Grade == 'H')
            {
                if (peer.Holding.Contains(item.Note) || !heads.Add(item.Note))
                {
                    throw new InvalidOperationException("이미 누른 롱노트입니다.");
                }
                continue;
            }
            finals.Add(item.Note);
            grades.Append(item.Grade);
        }
        if (grades.Length > 0)
        {
            var next = score.Apply(cmd.Offset, grades.ToString());
            if (next.Done && events[^1].Grade == 'H')
            {
                throw new InvalidOperationException("종료 후에는 롱노트를 시작할 수 없습니다.");
            }
            peer.Stats = next;
        }
        peer.Holding.UnionWith(heads);
        peer.Holding.ExceptWith(finals);
        peer.Judged.UnionWith(finals);
        peer.History.AddRange(events);
    }

    // 수락된 묶음의 동일한 재전송만 허용한다. H까지 포함한 위치이므로 홀드 머리도 두 번 전달되지 않는다.
    private static bool IsRetry(DuelSeat seat, DuelCommand cmd)
    {
        if (cmd.EventOffset is not int index || index == seat.History.Count)
        {
            return false;
        }
        if (index < 0 || cmd.Events is not { Length: > 0 and <= 256 } events ||
            index > seat.History.Count - events.Length ||
            !seat.History.GetRange(index, events.Length).SequenceEqual(events))
        {
            throw new InvalidOperationException("이벤트 수신 위치가 일치하지 않습니다.");
        }
        return true;
    }
}
