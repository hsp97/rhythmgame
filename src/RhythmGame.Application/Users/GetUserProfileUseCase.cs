using RhythmGame.Domain.Entities;
using RhythmGame.Application.Auth;

namespace RhythmGame.Application.Users
{
    public class GetUserProfileUseCase : IGetUserProfileUseCase
    {
        private readonly IUserRepository _userRepository;

        public GetUserProfileUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserProfileDto> ExecuteAsync(long userId, CancellationToken ct = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, ct) ?? throw new UserNotFoundException(userId);

            return new UserProfileDto(
                Id : user.Id,
                Username : user.Username,
                CreatedAT : user.CreatedAt,
                LastLoginAt : user.LastLoginAt
                );
            
        }

    }
}