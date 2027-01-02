namespace RhythmGame.Application.Pvp;

public sealed partial class DuelRooms
{
    private const int GraceSeconds = 15;

    // 인증 계정, 현재 경기와 개인 키가 모두 맞는 소켓만 기존 좌석에 연결한다.
    // 방이 이미 정리되었다면 호출자가 참가자 전용 영구 기록을 조회할 수 있다.
    public bool TryResume(DuelPeer connection, DuelCommand cmd)
    {
        lock (_gate)
        {
            if (connection.Retired || connection.Seat != null || cmd.Type != "resume" || cmd.Match == null ||
                !_rooms.TryGetValue(cmd.Code ?? "", out var room) || room.Match != cmd.Match ||
                room.Revision != cmd.Revision || room.Phase is not ("playing" or "saving" or "result") ||
                Now < room.Start || !CheckTimers(room))
            {
                return false;
            }
            var seat = room.Players.Find(p => p.UserId == connection.UserId && p.Ticket == cmd.Ticket);
            if (seat == null || seat.Left || (seat.Until > 0 && Now >= seat.Until))
            {
                return false;
            }
            var history = room.Players.First(p => p != seat).History;
            if (cmd.Seen < 0 || cmd.Seen > history.Count)
            {
                return false;
            }

            seat.Link?.Retire();
            seat.Link = connection;
            connection.Seat = seat;
            seat.Until = 0;

            // 상대가 보낸 이벤트의 미수신 구간만 복구한다. 실시간 상태보다 먼저 큐에 넣는다.
            for (int i = cmd.Seen; i < history.Count; i += 256)
            {
                var events = history.GetRange(i, Math.Min(256, history.Count - i));
                connection.Send(new { type = "replay", room.Match, events });
            }
            CheckTimers(room);
            room.Broadcast();
            return true;
        }
    }

    // 통신 단절은 명시적 기권과 구분한다. 시작 전에는 판정도 결과도 남기지 않는다.
    public void Disconnect(DuelPeer connection)
    {
        lock (_gate)
        {
            if (connection.Seat is { Search: not null } searching)
            {
                Withdraw(searching);
                return;
            }
            if (connection.Seat is not { Room: { } room } seat)
            {
                return;
            }
            if (room.Phase is not ("playing" or "saving" or "result") || Now < room.Start)
            {
                Close(room, "시작 전에 연결이 끊겨 대전이 취소되었습니다.");
                return;
            }
            connection.Retire();
            seat.Link = null;
            seat.Until = Now + GraceSeconds;
            room.Broadcast();
        }
    }

    // 로비 퇴장, 연주 중 기권, 관전 종료를 구분한다. 이미 끝난 점수는 변경하지 않는다.
    public void Leave(DuelPeer connection)
    {
        lock (_gate)
        {
            if (connection.Seat is { Search: not null } searching)
            {
                Withdraw(searching);
                return;
            }
            if (connection.Seat is not { Room: { } room } seat)
            {
                return;
            }
            if (room.Phase is not ("playing" or "saving" or "result") || Now < room.Start)
            {
                Close(room, "참가자가 퇴장하여 대전이 취소되었습니다.");
                return;
            }
            if (room.Phase == "playing" && !seat.Stats!.Done)
            {
                Finish(room, "forfeit", 2 - room.Players.IndexOf(seat));
            }
            Release(seat);
            Cleanup(room);
        }
    }

    // 소켓이 둘 다 사라진 경우에도 별도 작업이 유예와 방 제한 시간을 처리한다.
    public void Tick()
    {
        lock (_gate)
        {
            foreach (var room in _rooms.Values.ToArray())
            {
                CheckTimers(room);
            }
        }
    }

    private bool CheckTimers(DuelRoom room)
    {
        var now = Now;
        if (room.Deadline > 0 && now >= room.Deadline)
        {
            if (room.Phase == "offer")
            {
                ExpireOffer(room);
                return false;
            }
            if (room.Phase != "playing")
            {
                Close(room, "대전 준비 제한 시간을 초과했습니다.");
                return false;
            }
            // 판정을 끝내지 않은 쪽만 시간 초과다. 양쪽 모두 미완료라면 무승부다.
            var players = room.Players;
            int winner = players[0].Stats!.Done ? 1 : players[1].Stats!.Done ? 2 : 0;
            Finish(room, "timeout", winner);
            room.Broadcast();
        }
        bool changed = false;
        foreach (var seat in room.Players)
        {
            if (seat.Until == 0 || now < seat.Until)
            {
                continue;
            }
            if (room.Phase == "playing" && !seat.Stats!.Done)
            {
                var other = room.Players.First(p => p != seat);
                // 양쪽 모두 끊겼으면 두 번째 유예까지 기다려 소켓 종료 순서가 승패를 정하지 않게 한다.
                if (!other.Stats!.Done && other.Until > now)
                {
                    continue;
                }
                int winner = !other.Stats!.Done && other.Until > 0 ? 0 : 2 - room.Players.IndexOf(seat);
                Finish(room, "disconnected", winner);
            }
            Release(seat);
            changed = true;
        }
        if (changed)
        {
            Cleanup(room);
        }
        return _rooms.ContainsKey(room.Code);
    }

    private void Release(DuelSeat seat)
    {
        if (seat.Left)
        {
            return;
        }
        _active.Remove(seat.UserId);
        seat.Search = null;
        seat.Left = true;
        seat.Until = 0;
        seat.Room = null;
        seat.Link?.Retire();
        seat.Link = null;
    }

    // 마지막 소켓이 닫혀도 저장할 결과는 DB 확인까지 방에 남긴다.
    private void Cleanup(DuelRoom room)
    {
        if (room.Pending == null && room.Players.All(p => p.Left))
        {
            _rooms.Remove(room.Code);
            return;
        }
        room.Broadcast();
    }

    private void Close(DuelRoom room, string reason)
    {
        _rooms.Remove(room.Code);
        foreach (var player in room.Players)
        {
            player.Link?.Send(new { type = "closed", reason });
            Release(player);
        }
    }
}
