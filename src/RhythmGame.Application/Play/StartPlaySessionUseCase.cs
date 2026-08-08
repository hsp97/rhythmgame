using RhythmGame.Application.Common;
using RhythmGame.Application.Gacha;
using RhythmGame.Application.Songs;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Play
{
    public class StartPlaySessionUseCase
    {
        private readonly ISongRepository _songRepository;
        private readonly IGachaRepository _gachaRepository;
        private readonly IPlayRepository _playRepository;
        private readonly IUnitOfWork _unitOfWork;

        public StartPlaySessionUseCase
            (
            ISongRepository songRepository,
            IGachaRepository gachaRepository,
            IPlayRepository playRepository,
            IUnitOfWork unitOfWork
            )
        {
            _songRepository = songRepository;
            _gachaRepository = gachaRepository;
            _playRepository = playRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PlayStartResponse> ExecuteAsync(long userId, int songId, int keyMode, SongDifficulty difficulty, CancellationToken ct = default)
        {
            var song = await _songRepository.GetByIdAsync( songId, ct ) ?? throw new SongNotFoundException(songId);

            if(!song.IsPlayable)
            {
                throw new SongNotPlayableException(songId);
            }

            if (song.FindChart(keyMode, difficulty) is null)
            {
                throw new SongChartNotFoundException(songId, keyMode, difficulty);
            }

            if (!song.IsFree && !(await _gachaRepository.OwnsSongAsync(userId,songId,ct)))
            {
                throw new SongNotOwnedException(songId);
            }

            var expiresAt = DateTime.UtcNow.AddMilliseconds(song.DurationMs).AddSeconds(60);

            var session = PlaySession.Create(userId, songId, keyMode, difficulty, expiresAt);
            _playRepository.AddPlaySession(session);
            await _unitOfWork.SaveChangesAsync(ct);

            return new PlayStartResponse(session.SessionToken, expiresAt);
        }
    }
}
