using RhythmGame.Application.Common;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Wallets;

namespace RhythmGame.Application.Auth
{
    // 신규 계정 생성. 일반 가입과 구글 가입이 함께 쓴다.
    // 유저, 가입 보너스가 든 지갑, 천장을 한 트랜잭션으로 저장한다.
    public class UserAccountCreator
    {
        private readonly IUserRepository _userRepository;
        private readonly IWalletRepository _walletRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserAccountCreator(IUserRepository userRepository, IWalletRepository walletRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _walletRepository = walletRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(User user, CancellationToken ct = default)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            try
            {
                _userRepository.Add(user);
                await _unitOfWork.SaveChangesAsync(ct); // user.Id 먼저 발급

                var wallet = Wallet.Create(user.Id);
                wallet.Credit(SignupBonusConst.Coin);

                _userRepository.AddWallet(wallet);
                _userRepository.AddPityCounter(PityCounter.Create(user.Id));
                _walletRepository.AddCoinGrant(CoinGrant.Create(user.Id, SignupBonusConst.Coin, CoinGrantReason.SignupBonus));

                await _unitOfWork.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }
    }
}
