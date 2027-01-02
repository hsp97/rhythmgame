using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Common;

namespace RhythmGame.Api.Controllers;

// 로그인 화면에서 JWT를 받기 전에 조회할 수 있는 공개 배포 정보다.
[ApiController]
[Route("client/version")]
[AllowAnonymous]
public sealed class ClientVersionController(ClientRelease release) : ControllerBase
{
    // 배포 직후 이전 버전 정보가 캐시에 남지 않도록 한다.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public ActionResult<ClientRelease> Get()
    {
        return Ok(release);
    }
}
