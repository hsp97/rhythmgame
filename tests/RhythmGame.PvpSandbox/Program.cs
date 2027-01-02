using Microsoft.IdentityModel.Tokens;
using RhythmGame.Api;
using RhythmGame.Api.Authentication;
using RhythmGame.Application.Pvp;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

// 개발 PC에서만 사용하는 별도 프로세스다. 운영 API의 계정, JWT 키, DB를 읽지 않는다.
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Listen(System.Net.IPAddress.Loopback, 5261));
var secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
builder.Configuration["Jwt:SecretKey"] = secret;
builder.Configuration["Jwt:Issuer"] = "PvpSandbox";
builder.Configuration["Jwt:Audience"] = "LocalDuel";
builder.Services.AddJwtAuthentication(builder.Configuration);
// 운영과 동일한 복구·확정 작업을 쓰되 테스트 기록은 프로세스 메모리에만 둔다.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<DuelRooms>();
builder.Services.AddSingleton<IDuelResultStore, SandboxResults>();
builder.Services.AddHostedService<DuelRoomWorker>();
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.UseWebSockets();

long next = 0;
var rooms = app.Services.GetRequiredService<DuelRooms>();
var results = app.Services.GetRequiredService<IDuelResultStore>();
// 접속할 때마다 이 프로세스에서만 유효한 참가자와 만료되는 토큰을 발급한다.
app.MapGet("/guest", () =>
{
    long id = Interlocked.Increment(ref next);
    var signing = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)), SecurityAlgorithms.HmacSha256);
    var jwt = new JwtSecurityToken("PvpSandbox", "LocalDuel",
        [new Claim("sub", id.ToString())], expires: DateTime.UtcNow.AddMinutes(30), signingCredentials: signing);
    return Results.Text(new JwtSecurityTokenHandler().WriteToken(jwt));
});

// 곡 1번의 초기 데이터만 고정한다. 인증, 소켓 처리, 방 관리와 판정 계산은 서버 구현을 재사용한다.
app.MapGet("/pvp/ws", async (HttpContext context) =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        return;
    }
    long id = long.Parse(context.User.FindFirstValue("sub")!);
    var peer = new DuelPeer(id, $"테스터 {id}", [
        new(1, 4, "Normal", 681, 170040), new(1, 4, "Hard", 986, 170040),
        new(1, 6, "Normal", 559, 170040), new(1, 6, "Hard", 841, 170040)]);
    using var socket = await context.WebSockets.AcceptWebSocketAsync();
    await DuelSocket.Run(socket, peer, rooms, results, context.RequestAborted);
}).RequireAuthorization();
app.Run();

// 테스트에서도 동일 경기 ID의 두 번째 저장으로 최초 승패가 바뀌지 않게 한다.
internal sealed class SandboxResults(IConfiguration config) : IDuelResultStore
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, DuelResult> _saved = new();

    public Task<DuelResult> SaveAsync(DuelResult result, CancellationToken ct)
    {
        if (_saved.TryAdd(result.Match, result))
        {
            Console.WriteLine($"[PvP] saved {result.Match} {result.Reason} winner={result.Winner}");
            // 자동 테스트에서만 기권 기록을 저장한 직후 응답 유실을 한 번 재현한다.
            if (config.GetValue<bool>("SimulateLostAck") && result.Reason == "forfeit")
            {
                throw new IOException("저장 직후 응답 유실 테스트");
            }
        }
        else
        {
            Console.WriteLine($"[PvP] retry {result.Match}");
        }
        return Task.FromResult(_saved[result.Match]);
    }

    public Task<DuelResult?> FindAsync(string match, long userId, CancellationToken ct)
    {
        _saved.TryGetValue(match, out var result);
        return Task.FromResult(result?.Restore(userId) == null ? null : result);
    }
}
