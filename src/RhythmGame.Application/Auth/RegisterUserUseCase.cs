using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Auth
{
    // 회원가입 로직
    public class RegisterUserUseCase : IRegisterUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly UserAccountCreator _accountCreator;

        // 생성자
        public RegisterUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher, UserAccountCreator accountCreator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _accountCreator = accountCreator;
        }

        public async Task<RegisterUserResponse> ExecuteAsync(RegisterUserRequest request, CancellationToken ct = default)
        {
            // 유저 이름 중복 체크
            if (await _userRepository.ExistsByUsernameAsync(request.Username, ct)) { 
                throw new UsernameAlreadyTakenException(request.Username);
            }

            // 비밀번호 해시
            var passwordHash = _passwordHasher.Hash(request.Password);

            var user = User.Create(request.Username, passwordHash);
            await _accountCreator.CreateAsync(user, ct);

            return new RegisterUserResponse(
                Id: user.Id,
                Username: user.Username,
                CreatedAt: user.CreatedAt
            );
        }
    }
}
