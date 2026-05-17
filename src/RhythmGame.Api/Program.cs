using RhythmGame.Api.Authentication;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application;
using RhythmGame.Infrastructure;
using RhythmGame.Application.Common;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();   //운영 배포시 다시 켜야됨

app.UseAuthentication();    // 토큰 선 검증
app.UseAuthorization();     // user auth 통과 여부 결정

app.MapControllers();

app.Run();
