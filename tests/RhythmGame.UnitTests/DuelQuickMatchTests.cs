using System.Text.Json;
using RhythmGame.Application.Pvp;

namespace RhythmGame.UnitTests;

public sealed class DuelQuickMatchTests
{
    private static readonly DuelChart Easy = new(1, 4, "Easy", 100, 45000);
    private static readonly DuelChart Hard = new(1, 6, "Hard", 200, 45000);
    private static readonly DuelChart Next = new(2, 4, "Easy", 120, 60000);
    private static readonly DuelChart[] All = [Easy, Hard, Next];

    private sealed class Clock : TimeProvider
    {
        public int Seconds;
        public override long GetTimestamp() => Seconds * TimestampFrequency;
    }

    private readonly Clock _clock = new();
    private readonly DuelRooms _rooms;
    private readonly DuelPeer _a = Player(1);
    private readonly DuelPeer _b = Player(2);

    public DuelQuickMatchTests()
    {
        _rooms = new DuelRooms(_clock);
    }

    private static DuelPeer Player(int id) => new(id, $"User{id}", All);

    private static DuelCommand Queue(DuelChart chart, params DuelChart[] installed)
    {
        var charts = installed.Length == 0 ? All : installed;
        return new("queue", Keys: chart.Keys, Difficulty: chart.Difficulty,
            Available: charts.Select(c => c.Id).ToArray());
    }

    // 메시지를 한 건씩 읽어서 수락 대기와 로딩의 순서까지 검증한다.
    private static JsonElement Read(DuelPeer peer, string expected)
    {
        Assert.True(peer.Messages.TryRead(out var message));
        var state = JsonSerializer.SerializeToElement(message, JsonSerializerOptions.Web);
        string? type = state.GetProperty("type").GetString();
        Assert.Equal(expected, type == "state" ? state.GetProperty("phase").GetString() : type);
        return state;
    }

    private static DuelCommand Accept(JsonElement offer) => new("accept",
        Revision: offer.GetProperty("revision").GetInt32(), Match: offer.GetProperty("match").GetString());

    private DuelCommand Pair()
    {
        _rooms.Handle(_a, Queue(Easy));
        Read(_a, "searching");
        _rooms.Handle(_b, Queue(Hard));
        var a = Read(_a, "offer");
        var b = Read(_b, "offer");
        Assert.Equal(Accept(a), Accept(b));
        Assert.Equal(1, a.GetProperty("songId").GetInt32());
        Assert.Equal(Easy.Id, a.GetProperty("players")[0].GetProperty("stats").GetProperty("chart").GetProperty("id").GetString());
        Assert.Equal(Hard.Id, b.GetProperty("players")[1].GetProperty("stats").GetProperty("chart").GetProperty("id").GetString());
        return Accept(a);
    }

    [Fact]
    public void DifferentChoicesNeedTwoAcceptancesAndKeepTheirChartsDuringLoading()
    {
        var accept = Pair();
        _clock.Seconds = 9;
        _rooms.Handle(_a, accept);
        _rooms.Handle(_a, accept);
        var pending = Read(_a, "offer");
        Assert.Equal(6, pending.GetProperty("offerSeconds").GetDouble());
        Assert.True(Read(_b, "offer").GetProperty("players")[0].GetProperty("ready").GetBoolean());
        Assert.False(_a.Messages.TryRead(out _));
        _rooms.Handle(_b, accept);
        _rooms.Handle(_b, accept);
        Assert.Equal(accept.Match, Read(_a, "loading").GetProperty("match").GetString());
        Read(_b, "loading");
        Assert.False(_b.Messages.TryRead(out _));
        _clock.Seconds = 16;
        _rooms.Tick();
        _rooms.Handle(_a, accept with { Type = "loaded", Media = "same", Notes = Easy.Notes,
            ChartHash = "a", RivalHash = "b" });
        Read(_a, "loading");
        _rooms.Handle(_b, accept with { Type = "loaded", Media = "same", Notes = Hard.Notes,
            ChartHash = "b", RivalHash = "a" });
        Read(_a, "scheduled");
    }

    [Theory]
    [InlineData(5, "Easy")]
    [InlineData(4, "Expert")]
    [InlineData(6, "Hard")]
    public void InvalidOrUnownedChoicesDoNotReserveAccount(int keys, string difficulty)
    {
        var locked = new DuelPeer(1, "A", [Easy]);
        _rooms.Handle(locked, Queue(Easy) with { Keys = keys, Difficulty = difficulty });
        Read(locked, "error");
        _rooms.Handle(_a, Queue(Easy));
        Read(_a, "searching");
    }

    [Fact]
    public void BothMustHaveTheOpponentChartAndCompatibleSong()
    {
        _rooms.Handle(_a, Queue(Easy, Easy));
        _rooms.Handle(_b, Queue(Hard, Easy, Hard));
        var other = Player(3);
        _rooms.Handle(other, Queue(Next, Next));
        _clock.Seconds = 90;
        _rooms.Tick();
        foreach (var peer in new[] { _a, _b, other })
        {
            Read(peer, "searching");
            Assert.False(peer.Messages.TryRead(out _));
        }

        // 조건이 일치하지 않는 대기자를 건너뛰고 설치 조건이 맞는 상대와만 연결된다.
        var last = Player(4);
        _rooms.Handle(last, Queue(Hard, Hard));
        Read(_b, "offer");
        Read(last, "offer");
        Assert.False(_a.Messages.TryRead(out _));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void QueueAndCodeRoomsShareAccountLimitUntilCancelled(bool disconnect)
    {
        _rooms.Handle(_a, Queue(Easy));
        Read(_a, "searching");
        var duplicate = Player(1);
        var create = new DuelCommand("create", Available: [Easy.Id]);
        _rooms.Handle(duplicate, create);
        Read(duplicate, "error");
        _rooms.Handle(duplicate, Queue(Hard));
        Read(duplicate, "error");
        if (disconnect)
        {
            _rooms.Disconnect(_a);
        }
        else
        {
            _rooms.Handle(_a, new("leave"));
        }
        _rooms.Handle(duplicate, create);
        Read(duplicate, "lobby");
        var secondLogin = Player(1);
        _rooms.Handle(secondLogin, Queue(Easy));
        Read(secondLogin, "error");
        _rooms.Handle(_b, Queue(Easy));
        Read(_b, "searching");
        Assert.False(_b.Messages.TryRead(out _));
    }

    // 먼저 대기한 계정의 순번을 지키고 예전 제안의 수락은 다음 상대에게 전달하지 않는다.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WithdrawalKeepsOtherPlayersOrderAndInvalidatesOldOffer(bool disconnect)
    {
        var old = Pair();
        _rooms.Handle(_a, old);
        Read(_a, "offer");
        Read(_b, "offer");
        var third = Player(3);
        _rooms.Handle(third, Queue(Next, Next));
        Read(third, "searching");
        if (disconnect)
        {
            _rooms.Disconnect(_b);
        }
        else
        {
            _rooms.Handle(_b, old with { Type = "leave" });
        }
        var next = Read(_a, "offer");
        Assert.Equal(1, next.GetProperty("seat").GetInt32());
        Assert.Equal(2, next.GetProperty("songId").GetInt32());
        Assert.False(next.GetProperty("players")[0].GetProperty("ready").GetBoolean());
        Assert.NotEqual(old.Match, Accept(next).Match);
        Read(third, "offer");
        _rooms.Handle(_a, old);
        Assert.False(third.Messages.TryRead(out _));
        _rooms.Handle(third, Accept(next));
        Read(_a, "offer");
        Assert.Empty(_rooms.PendingResults());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExactDeadlineDropsUnresponsivePlayerAndRequeuesOnlyAcceptedPlayer(bool tick)
    {
        var accept = Pair();
        _rooms.Handle(_a, accept);
        Read(_a, "offer");
        Read(_b, "offer");
        _clock.Seconds = 15;
        if (tick)
        {
            _rooms.Tick();
        }
        else
        {
            _rooms.Handle(_b, accept);
        }
        Read(_b, "closed");
        Read(_a, "searching");
        Assert.Empty(_rooms.PendingResults());
        var returning = Player(2);
        _rooms.Handle(returning, Queue(Hard));
        Assert.NotEqual(accept.Match, Accept(Read(returning, "offer")).Match);
    }

    [Fact]
    public void UnansweredOfferReleasesBothAccounts()
    {
        Pair();
        _clock.Seconds = 15;
        _rooms.Tick();
        Read(_a, "closed");
        Read(_b, "closed");
        var nextA = Player(1);
        var nextB = Player(2);
        _rooms.Handle(nextA, Queue(Hard));
        Read(nextA, "searching");
        _rooms.Handle(nextB, Queue(Hard));
        Read(nextA, "offer");
        Read(nextB, "offer");
        Assert.Empty(_rooms.PendingResults());
    }

    [Fact]
    public void OldestCompatiblePlayerIsChosenAfterRequeue()
    {
        var first = Player(1);
        var second = Player(2);
        _rooms.Handle(first, Queue(Easy, Easy));
        _rooms.Handle(second, Queue(Next, Next));
        Read(first, "searching");
        Read(second, "searching");
        var both = Player(3);
        _rooms.Handle(both, Queue(Easy));
        Read(first, "offer");
        _rooms.Disconnect(both);
        Read(first, "searching");
        var another = Player(4);
        _rooms.Handle(another, Queue(Easy));
        Read(first, "offer");
        Assert.False(second.Messages.TryRead(out _));
    }

    // 여러 소켓이 동시에 등록돼도 각 계정은 한 제안에 한 번만 연결되어야 한다.
    [Fact]
    public void ConcurrentSearchPairsEachAccountExactlyOnce()
    {
        var peers = Enumerable.Range(1, 40).Select(Player).ToArray();
        Parallel.ForEach(peers, peer =>
        {
            _rooms.Handle(peer, Queue(Hard));
        });
        var pairs = new List<string>();
        foreach (var peer in peers)
        {
            string? id = null;
            while (peer.Messages.TryRead(out var packet))
            {
                var state = JsonSerializer.SerializeToElement(packet, JsonSerializerOptions.Web);
                if (state.GetProperty("phase").GetString() == "offer")
                {
                    Assert.Null(id);
                    id = state.GetProperty("match").GetString();
                }
            }
            Assert.NotNull(id);
            pairs.Add(id);
        }
        Assert.Equal(20, pairs.Distinct().Count());
        Assert.All(pairs.GroupBy(id => id), pair => Assert.Equal(2, pair.Count()));
    }
}
