using NBomber.CSharp;
using NBomber.Http.CSharp;

var httpClient = new HttpClient();
var baseUrl = "http://localhost:5258";   // 서버 주소 (HTTP 포트)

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