using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RhythmGame.Api.Authentication;
using RhythmGame.Application;
using RhythmGame.Application.Common;
using RhythmGame.Infrastructure;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Serilog: 콘솔 구조화 로깅 + 기본 프레임워크 로그는 Warning으로 (소음 제거)
builder.Host.UseSerilog((context, config) =>
    config
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .WriteTo.Console());

// Add services to the container.

builder.Services.AddControllers();

// Unity Player Settings의 Version과 맞춘다. 배포 시 ClientVersion__Latest로 지정한다.
builder.Services.AddSingleton(new ClientRelease(builder.Configuration["ClientVersion:Latest"] ?? "1.0"));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
// 방은 두 요청이 공유하되 플레이어 인증과 곡 권한 조회는 기존 요청 범위를 사용한다.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<RhythmGame.Application.Pvp.DuelRooms>();
// 두 연결이 모두 끊겨도 유예 만료와 결과 저장을 진행한다.
builder.Services.AddHostedService<RhythmGame.Api.DuelRoomWorker>();

builder.Services.AddHttpContextAccessor();  // 이게 있어야 IHttpContextAccessor 주입가능
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();  // IHttpContextAccessor 주입받음

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 로깅 글로벌 선언
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var logger = context.HttpContext.RequestServices
            .GetRequiredService<ILogger<Program>>();

        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                x => x.Key,
                x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
            );

        // 콘솔창에서 깨져서 포맷 변경
        var formatted = string.Join("; ", errors.Select(kv => $"{kv.Key}: [{string.Join(", ", kv.Value)}]"));

        logger.LogWarning("Model validation failed: {@Errors}", formatted);

        return new BadRequestObjectResult(new
        {
            title = "Validation failed",
            errors
        });
    };
});


var app = builder.Build();

// Serilog 로그에 진짜 클라 IP 기록
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor
                     | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<RhythmGame.Infrastructure.Persistence.RhythmGameDbContext>();
    db.Database.Migrate();   // 시작 시 마이그레이션 자동 적용
}

app.UseSerilogRequestLogging(); // 요청 1건당 한 줄(메서드·경로·상태·소요시간) 요약 로그



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();              // /openapi/v1.json (스펙 JSON 생성)
    app.MapScalarApiReference();   // /scalar/v1 (스펙을 UI로 보여줌)
}

// app.UseHttpsRedirection();  // 운영 배포시 다시 켜야됨, caddy(리버스프록시) 사용하니 필요x

app.UseAuthentication();    // 토큰 선 검증
app.UseAuthorization();     // user auth 통과 여부 결정

app.UseWebSockets();
app.MapControllers();

app.Run();
