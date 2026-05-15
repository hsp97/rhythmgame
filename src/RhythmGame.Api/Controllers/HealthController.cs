using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Health;
using RhythmGame.Infrastructure.Persistence;
using System;

namespace RhythmGame.Api.Controllers;

[ApiController]
[Route("checkhealth")]
public class HealthController : ControllerBase
{
	// db 연결 인스턴스 주입
	private readonly RhythmGameDbContext _db;
	public HealthController(RhythmGameDbContext db)
	{
		_db = db;
	}

	[HttpGet]
	public async Task<ActionResult<HealthStatusDto>> Get()
	{
		var dbConnected = await _db.Database.CanConnectAsync();

		var response = new HealthStatusDto(
			Status: dbConnected ? "healthy" : "degraded",
			Database: dbConnected ? "connected" : "disconnected",
			ServerTimeUtc: DateTime.UtcNow
            );

		return Ok(response);
	}
}
