using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Users
{
    public interface IGetUserProfileUseCase
    {
        Task<UserProfileDto> ExecuteAsync(long userId, CancellationToken ct=default);
    }
}