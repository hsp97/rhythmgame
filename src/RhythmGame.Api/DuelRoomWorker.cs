using RhythmGame.Application.Pvp;

namespace RhythmGame.Api;

// 소켓 수와 무관한 공용 타이머다. DB가 지연돼도 유예 시간 계산은 계속한다.
public sealed class DuelRoomWorker(DuelRooms rooms, IServiceScopeFactory scopes, ILogger<DuelRoomWorker> logger)
    : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.WhenAll(CheckRooms(stoppingToken), SaveResults(stoppingToken));
    }

    private async Task CheckRooms(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(250));
        while (await timer.WaitForNextTickAsync(ct))
        {
            rooms.Tick();
        }
    }

    // 실패한 경기만 대기 목록에 남긴다. 같은 스냅샷과 경기 ID를 사용해 재시도한다.
    private async Task SaveResults(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(200));
        while (await timer.WaitForNextTickAsync(ct))
        {
            bool failed = false;
            foreach (var pending in rooms.PendingResults())
            {
                try
                {
                    await using var scope = scopes.CreateAsyncScope();
                    var store = scope.ServiceProvider.GetRequiredService<IDuelResultStore>();
                    rooms.Commit(await store.SaveAsync(pending, ct));
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    failed = true;
                    logger.LogWarning(ex, "대전 {Match} 저장 실패. 잠시 후 재시도합니다.", pending.Match);
                }
            }
            if (failed)
            {
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
            }
        }
    }
}
