using RhythmGame.Application.Common;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Auth
{
    // 회원가입 로직
    public class RegisterUserUseCase : IRegisterUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        // 생성자
        public RegisterUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<RegisterUserResponse> ExecuteAsync(RegisterUserRequest request, CancellationToken ct = default)
        {
            // 유저 이름 중복 체크
            if (await _userRepository.ExistsByUsernameAsync(request.Username, ct)) { 
                throw new UsernameAlreadyTakenException(request.Username);
            }

            // 비밀번호 해시
            var passwordHash = _passwordHasher.Hash(request.Password);

            // db 트랜잭션
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            try
            {
                // 유저 생성 및 저장 (ID 발급)
                var user = User.Create(request.Username, passwordHash);
                _userRepository.Add(user);
                await _unitOfWork.SaveChangesAsync(ct); // user.Id 먼저 발급

                var wallet = Wallet.Create(user.Id);
                var pity = PityCounter.Create(user.Id);

                _userRepository.AddWallet(wallet);
                _userRepository.AddPityCounter(pity);

                await _unitOfWork.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);

                return new RegisterUserResponse(
                    Id: user.Id,
                    Username: user.Username,
                    CreatedAt: user.CreatedAt
                );

            }
            catch (Exception ex) 
            {
                await transaction.RollbackAsync(ct);
                throw;
            }

        }
    }
}