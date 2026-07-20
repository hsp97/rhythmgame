using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Api.Authentication;
using RhythmGame.Application.Common;
using RhythmGame.Application.Ranking;

namespace RhythmGame.Api.Controllers
{
    [ApiController]
    [Route("ranking")]
    public class RankingController : ControllerBase
    {
        private readonly GetRankingUseCase _getRankingUseCase;
        private readonly ICurrentUserService _currentUserService;

        public RankingController(
            GetRankingUseCase getRankingUseCase,
            ICurrentUserService currentUserService
            )
        {
            _getRankingUseCase = getRankingUseCase;
            _currentUserService = currentUserService;
        }

        // 상위 랭크
        [HttpGet("songs/{songId:int}")]
        public async Task<ActionResult<IReadOnlyList<RankingEntry>>> Top(
            int songId, [FromQuery] int count = 10, [FromQuery] int keyMode = 6)
        {
            if (keyMode != 4 && keyMode != 6)
            {
                return BadRequest("keyMode는 4 또는 6");
            }

            // 안전 범위로 클램프
            count = Math.Clamp(count, 1, 100);

            var top = await _getRankingUseCase.TopAsync(songId, keyMode, count);
            return Ok(top);
        }

        // 내 랭크
        [Authorize]
        [HttpGet("songs/{songId:int}/me")]
        public async Task<ActionResult<RankingEntry>> MyRank(int songId, [FromQuery] int keyMode = 6)
        {
            if (keyMode != 4 && keyMode != 6)
            {
                return BadRequest("keyMode는 4 또는 6");
            }

            if (_currentUserService.UserId is not long userId)
            {
                return Unauthorized();
            }

            var entry = await _getRankingUseCase.MyRankAsync(songId, keyMode, userId);
            if (entry == null) return NotFound();
            return Ok(entry);
        }
    }
}
