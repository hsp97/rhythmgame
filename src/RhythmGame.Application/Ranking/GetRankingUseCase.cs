using RhythmGame.Application.Auth;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace RhythmGame.Application.Ranking
{
    public class GetRankingUseCase
    {
        private readonly IRankingService _rankingService;
        private readonly IUserRepository _userRepository;

        public GetRankingUseCase(IRankingService rankingService, IUserRepository userRepository)
        {
            _rankingService = rankingService;
            _userRepository = userRepository;
        }

        public async Task<IReadOnlyList<RankedPlayerDto>> TopAsync(int songId, int keyMode, SongDifficulty difficulty, int count, CancellationToken ct = default)
        {
            var entries = await _rankingService.GetTopAsync(songId, keyMode, difficulty, count);

            if (entries.Count == 0)
            {
                return System.Array.Empty<RankedPlayerDto>();
            }

            // 상위 user id 만
            var ids = entries.Select(e => e.UserId).ToList();

            // 상위 id 들 닉네임
            var names = await _userRepository.GetDisplayNamesByIdsAsync(ids, ct);

            return entries.Select(e => new RankedPlayerDto(
                e.UserId,
                names.TryGetValue(e.UserId, out var name) && !string.IsNullOrEmpty(name) ? name : $"Player{e.UserId}",
                e.Rank,
                e.Score
                )).ToList();
        }

        // 내 등수 (닉네임 포함)
        public async Task<RankedPlayerDto?> MyRankAsync(int songId, int keyMode, SongDifficulty difficulty, long userId, CancellationToken ct = default)
        {
            var entry = await _rankingService.GetUserRankAsync(songId, keyMode, difficulty, userId);
            if (entry is null)
            {
                return null;
            }
                
            var names = await _userRepository.GetDisplayNamesByIdsAsync(new[] { userId }, ct);
            string username = names.TryGetValue(userId, out var name) && !string.IsNullOrEmpty(name) ? name : "(알 수 없음)";
            return new RankedPlayerDto(entry.UserId, username, entry.Rank, entry.Score);
        }
    }
}
