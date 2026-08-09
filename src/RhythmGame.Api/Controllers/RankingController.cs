using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Api.Authentication;
using RhythmGame.Application.Common;
using RhythmGame.Application.Ranking;
using RhythmGame.Domain.Entities;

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
        public async Task<ActionResult<IReadOnlyList<RankedPlayerDto>>> Top(
            int songId, [FromQuery] int count = 10, [FromQuery] int keyMode = 6, [FromQuery] string difficulty = "Normal")
        {
            if (keyMode != 4 && keyMode != 6)
            {
                return BadRequest("keyMode는 4 또는 6");
            }

            if (!Enum.TryParse<SongDifficulty>(difficulty, ignoreCase: true, out var diff) || !Enum.IsDefined(diff))
            {
                return BadRequest("difficulty는 Easy, Normal, Hard 중 하나");
            }


            // 안전 범위로 클램프
            count = Math.Clamp(count, 1, 100);

            var top = await _getRankingUseCase.TopAsync(songId, keyMode, diff, count);
            return Ok(top);
        }

        // 내 랭크
        [Authorize]
        [HttpGet("songs/{songId:int}/me")]
        public async Task<ActionResult<RankedPlayerDto>> MyRank(int songId, [FromQuery] int keyMode = 6, [FromQuery] string difficulty = "Normal")
        {
            if (keyMode != 4 && keyMode != 6)
            {
                return BadRequest("keyMode는 4 또는 6");
            }

            if (!Enum.TryParse<SongDifficulty>(difficulty, ignoreCase: true, out var diff) || !Enum.IsDefined(diff))
            {
                return BadRequest("difficulty는 Easy, Normal, Hard 중 하나");
            }

            if (_currentUserService.UserId is not long userId)
            {
                return Unauthorized();
            }

            var entry = await _getRankingUseCase.MyRankAsync(songId, keyMode, diff, userId);
            if (entry == null) return NotFound();
            return Ok(entry);
        }
    }
}
