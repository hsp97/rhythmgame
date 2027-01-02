using NBomber.CSharp;
using NBomber.Http.CSharp;
using System.Net.Http.Json;

var httpClient = new HttpClient();
// 부하 테스트 로그인에도 실제 배포 버전 헤더를 넣는다.
httpClient.DefaultRequestHeaders.Add("X-Client-Version", Environment.GetEnvironmentVariable("CLIENT_LATEST_VERSION") ?? "1.0");
var baseUrl = "http://localhost:5258";   // 서버 주소 (HTTP 포트)

/*
 * health 체크
var scenario = Scenario.Create("health_smoke", async context =>
{
    var request = Http.CreateRequest("GET", $"{baseUrl}/checkhealth");
    var response = await Http.Send(httpClient, request);
    return response;
})
.WithoutWarmUp()
.WithLoadSimulations(
    // 20개를 동시에 유지하며 15초간 반복
    Simulation.KeepConstant(copies: 20, during: TimeSpan.FromSeconds(15))
);

NBomberRunner
    .RegisterScenarios(scenario)
    .Run();
*/

// 로그인 → 토큰 (부하 전 1회)
var loginResp = await httpClient.PostAsJsonAsync($"{baseUrl}/auth/login",
    new { username = "gachatest_70440", password = "Test1234!" });
var login = await loginResp.Content.ReadFromJsonAsync<LoginResult>();
var token = login!.accessToken;

// 멱등성 키 1개 고정 (모든 요청이 같은 키 사용 → dedup 대상)
var idemKey = Guid.NewGuid().ToString();

var scenario = Scenario.Create("gacha_idempotency", async context =>
{
    var request = Http.CreateRequest("POST", $"{baseUrl}/me/pullGacha")
        .WithHeader("Authorization", $"Bearer {token}")
        //.WithHeader("Idempotency-Key", idemKey);   //  전부 동일 키
        .WithHeader("Idempotency-Key", Guid.NewGuid().ToString());  // 매번 새 키
    var response = await Http.Send(httpClient, request);
    return response;
})
.WithoutWarmUp()
.WithLoadSimulations(
    Simulation.KeepConstant(copies: 30, during: TimeSpan.FromSeconds(5))  // 30 동시 × 5초
);

NBomberRunner.RegisterScenarios(scenario).Run();

record LoginResult(string accessToken, DateTime expireAtUtc, string username);
