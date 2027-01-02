using System.Net.WebSockets;
using System.Text.Json;
using RhythmGame.Application.Pvp;

namespace RhythmGame.Api;

// 각 연결에 송신과 수신 작업을 하나씩 둔다. 방에서 만든 스냅샷은 같은 순서로 전송한다.
public static class DuelSocket
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static async Task Run(WebSocket socket, DuelPeer peer, DuelRooms rooms,
        IDuelResultStore results, CancellationToken aborted)
    {
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(aborted);
        var ct = lifetime.Token;

        async Task Receive()
        {
            // 큰 채보 목록도 조각난 WebSocket 프레임을 모두 합친 후 한 번만 역직렬화한다.
            bool first = true;
            var buffer = new byte[32768];
            while (!ct.IsCancellationRequested)
            {
                // 양방향 통신이 멎은 소켓도 감지한다. 클라이언트는 2초마다 생존 신호를 보낸다.
                using var idle = CancellationTokenSource.CreateLinkedTokenSource(ct);
                idle.CancelAfter(TimeSpan.FromSeconds(10));
                int length = 0;
                ValueWebSocketReceiveResult part;
                do
                {
                    if (length == buffer.Length)
                    {
                        return;
                    }
                    part = await socket.ReceiveAsync(buffer.AsMemory(length), idle.Token);
                    if (part.MessageType != WebSocketMessageType.Text)
                    {
                        return;
                    }
                    length += part.Count;
                }
                while (!part.EndOfMessage);
                var command = JsonSerializer.Deserialize<DuelCommand>(buffer.AsSpan(0, length), Json);
                if (command == null)
                {
                    return;
                }
                // 복귀가 첫 요청일 때만 기존 좌석을 인계한다. 종료된 방은 본인의 기록만 조회한다.
                if (first && command.Type is "resume" or "result" && Guid.TryParseExact(command.Match, "N", out _))
                {
                    if (command.Type == "result" || !rooms.TryResume(peer, command))
                    {
                        peer.ReplyWithArchive(await results.FindAsync(command.Match!, peer.UserId, ct));
                    }
                }
                else
                {
                    rooms.Handle(peer, command);
                }
                first = false;
            }
        }

        async Task Send()
        {
            await foreach (var message in peer.Messages.ReadAllAsync(ct))
            {
                var data = JsonSerializer.SerializeToUtf8Bytes(message, Json);
                await socket.SendAsync(data.AsMemory(), WebSocketMessageType.Text, true, ct);
            }
        }

        var tasks = new[] { Receive(), Send() };
        try
        {
            // 한 작업이 끝나면 나머지도 취소해 전송 대기가 방에 남지 않게 한다.
            await Task.WhenAny(tasks);
            lifetime.Cancel();
            await Task.WhenAll(tasks);
        }
        catch (Exception ex) when (ex is WebSocketException or OperationCanceledException or JsonException or IOException)
        {
            // 연결 종료와 해석 불가능한 메시지는 아래에서 연결 단절로 처리한다.
        }
        finally
        {
            rooms.Disconnect(peer);
        }
    }
}
