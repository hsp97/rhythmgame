using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Auth;
using RhythmGame.Application.Common;
using RhythmGame.Application.Inventorys;
using RhythmGame.Application.Pvp;
using RhythmGame.Application.Songs;

namespace RhythmGame.Api.Controllers;

[ApiController, Authorize, Route("pvp")]
public sealed class PvpController(ICurrentUserService user, IUserRepository users,
    GetSongsUseCase songs, GetInventoryUseCase inventory, DuelRooms rooms, IDuelResultStore results) : ControllerBase
{
    // 기존 JWT의 sub로 참가자를 고정한다. 소켓 요청 본문에는 계정 ID나 토큰을 받지 않는다.
    [HttpGet("ws")]
    public async Task<IActionResult> Open(CancellationToken ct)
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            return BadRequest();
        }
        if (user.UserId is not long id)
        {
            return Unauthorized();
        }

        var profile = await users.GetByIdAsync(id, ct);
        if (profile == null)
        {
            return Unauthorized();
        }

        // 연결 시점의 플레이 권한만 보관하고 방 관리자에는 DB 컨텍스트를 넘기지 않는다.
        var owned = (await inventory.ExecuteAsync(id, ct)).Select(item => item.SongId).ToHashSet();
        var charts = new List<DuelChart>();
        foreach (var song in await songs.ExecuteAsync(ct))
        {
            if (!song.IsPlayable || (!song.IsFree && !owned.Contains(song.Id)))
            {
                continue;
            }
            foreach (var chart in song.Charts)
            {
                charts.Add(new DuelChart(song.Id, chart.KeyMode, chart.Difficulty, chart.NoteCount, song.DurationMs));
            }
        }

        var peer = new DuelPeer(id, profile.DisplayName ?? "플레이어", charts);
        using var socket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        await DuelSocket.Run(socket, peer, rooms, results, ct);
        return new EmptyResult();
    }
}
