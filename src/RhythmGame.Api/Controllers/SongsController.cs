using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RhythmGame.Application.Songs;

namespace RhythmGame.Api.Controllers
{
    [ApiController]
    [Route("songs")]
    public class SongsController : ControllerBase
    {
        private readonly IGetSongsUseCase _getSongsUseCase;

        public SongsController(IGetSongsUseCase getSongsUseCase)
        {
            _getSongsUseCase = getSongsUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<SongDto>>> GetSongs(CancellationToken ct=default)
        {
            var songs = await _getSongsUseCase.ExecuteAsync(ct);
            return Ok(songs);
        }
    }
}