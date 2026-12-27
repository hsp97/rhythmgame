using RhythmGame.Application.Gacha;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;

namespace RhythmGame.UnitTests;

public class PullGachaUseCaseTests
{
    private const long UserId = 1;

    private static InMemoryStore CreateStore(int coin)
    {
        var store = new InMemoryStore();
        store.Pool.Add(new GachaCandidate(6, SongRarity.R));
        store.Pool.Add(new GachaCandidate(7, SongRarity.SR));
        store.Pool.Add(new GachaCandidate(8, SongRarity.SR));
        store.Pool.Add(new GachaCandidate(4, SongRarity.SSR));

        var wallet = Wallet.Create(UserId);
        wallet.Credit(coin);
        store.AddWallet(wallet);
        store.AddPityCounter(PityCounter.Create(UserId));
        return store;
    }

    private static PullGachaUseCase CreateUseCase(InMemoryStore store, int seed = 0)
        => new(store, store, new GachaRoller(new Random(seed)), store);

    [Fact]
    public async Task Pull_NeverReturnsOwnedSong_UntilPoolIsEmpty()
    {
        for (var seed = 0; seed < 200; seed++)
        {
            var store = CreateStore(coin: 100);
            var useCase = CreateUseCase(store, seed);

            var songIds = new HashSet<int>();
            for (var i = 0; i < store.Pool.Count; i++)
            {
                var result = await useCase.ExecuteAsync(UserId, $"key-{i}");
                Assert.True(songIds.Add(result.SongId));
                Assert.Equal(100 - GachaConst.PullCost * (i + 1), result.Balance);   // 환불 없음
            }

            // 다 모은 뒤에는 코인을 쓰지 않고 실패
            var before = store.Wallets[0].Balance;
            await Assert.ThrowsAsync<GachaPoolEmptyException>(() => useCase.ExecuteAsync(UserId, "key-last"));
            Assert.Equal(before, store.Wallets[0].Balance);
            Assert.Equal(store.Pool.Count, store.Pulls.Count);
        }
    }

    [Fact]
    public async Task Pull_SameIdempotencyKey_ReturnsSameSongAndChargesOnce()
    {
        var store = CreateStore(coin: 100);
        var useCase = CreateUseCase(store);

        var first = await useCase.ExecuteAsync(UserId, "same");
        var second = await useCase.ExecuteAsync(UserId, "same");

        Assert.Equal(first, second);
        Assert.Single(store.Inventories);
        Assert.Equal(100 - GachaConst.PullCost, store.Wallets[0].Balance);
    }

    [Fact]
    public async Task Pull_NotEnoughCoin()
    {
        var store = CreateStore(coin: GachaConst.PullCost - 1);
        await Assert.ThrowsAsync<InsufficientCoinException>(() => CreateUseCase(store).ExecuteAsync(UserId, "key"));
        Assert.Empty(store.Inventories);
    }
}
