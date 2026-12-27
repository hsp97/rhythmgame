using RhythmGame.Application.Auth;
using RhythmGame.Application.Gacha;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;

namespace RhythmGame.UnitTests;

public class SignupTests
{
    private readonly InMemoryStore _store = new();

    private UserAccountCreator Creator => new(_store, _store, _store);

    [Fact]
    public async Task Register_GivesCoinForExactlyTwoPulls()
    {
        await new RegisterUserUseCase(_store, new FakeHasher(), Creator)
            .ExecuteAsync(new RegisterUserRequest("tester", "Test1234!"));

        await AssertExactlyTwoPullsAsync();
    }

    [Fact]
    public async Task GoogleLogin_GivesBonusOnlyOnFirstLogin()
    {
        var useCase = new GoogleLoginUseCase(new FakeGoogle(), _store, new FakeJwt(), Creator, _store);

        await useCase.ExecuteAsync("code", "verifier", "uri");
        await useCase.ExecuteAsync("code", "verifier", "uri");   // 재로그인

        Assert.Single(_store.Users);
        await AssertExactlyTwoPullsAsync();
    }

    private async Task AssertExactlyTwoPullsAsync()
    {
        var wallet = Assert.Single(_store.Wallets);
        Assert.Single(_store.Pities);
        Assert.Equal(1, _store.Commits);

        // 지급액과 감사 로그 일치
        var grant = Assert.Single(_store.Grants);
        Assert.Equal(CoinGrantReason.SignupBonus, grant.Reason);
        Assert.Equal(wallet.Balance, grant.Amount);

        for (var id = 1; id <= 5; id++) _store.Pool.Add(new GachaCandidate(id, SongRarity.R));
        var pull = new PullGachaUseCase(_store, _store, new GachaRoller(new Random(0)), _store);

        await pull.ExecuteAsync(wallet.UserId, "1");
        await pull.ExecuteAsync(wallet.UserId, "2");
        Assert.Equal(0, wallet.Balance);
        await Assert.ThrowsAsync<InsufficientCoinException>(() => pull.ExecuteAsync(wallet.UserId, "3"));
    }

    private sealed class FakeHasher : IPasswordHasher
    {
        public string Hash(string password) => "hash";
        public bool Verify(string password, string passwordHash) => true;
    }

    private sealed class FakeGoogle : IGoogleTokenVerifier
    {
        public Task<GoogleUserInfo> ExchangeCodeAsync(string code, string codeVerifier, string redirectUri, CancellationToken ct = default)
            => Task.FromResult(new GoogleUserInfo("sub", "tester@example.com", "tester"));
    }

    private sealed class FakeJwt : IJwtTokenGenerator
    {
        public (string Token, DateTime ExpiresAtUtc) Generate(User user) => ("token", DateTime.UtcNow);
    }
}
