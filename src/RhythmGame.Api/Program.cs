using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application;
using RhythmGame.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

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
        var formatted = string.Join("; ",errors.Select(kv => $"{kv.Key}: [{string.Join(", ", kv.Value)}]"));

        logger.LogWarning("Model validation failed: {@Errors}", formatted);

        return new BadRequestObjectResult(new
        {
            title = "Validation failed",
            errors
        });
    };
});

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
