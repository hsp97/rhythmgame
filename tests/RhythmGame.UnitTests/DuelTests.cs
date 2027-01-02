using System.Text.Json;
using RhythmGame.Application.Pvp;

namespace RhythmGame.UnitTests;

public class DuelTests
{
    private static readonly DuelChart Easy = new(1, 4, "Easy", 100, 15000);
    private static readonly DuelChart Hard = new(1, 6, "Hard", 200, 15000);

    [Fact]
    public void AccuracyCanBeatDifficultyButHardHasHigherCeiling()
    {
        var easy = new DuelScore(Easy).Apply(0, new string('P', 99) + "M");
        var hard = new DuelScore(Hard).Apply(0, new string('P', 122) + new string('G', 78));
        Assert.Equal(891000, easy.Score);
        Assert.Equal(870000, hard.Score);
        Assert.Equal(1, DuelScore.Winner(easy, hard));
        var perfect = new DuelScore(Hard).Apply(0, new string('P', 200));
        Assert.Equal(1000000, perfect.Score);
        Assert.Equal(2, DuelScore.Winner(easy, perfect));
    }

    [Fact]
    public void EqualDamageAndComboHealingAreIndependentOfChart()
    {
        foreach (var chart in new[] { Easy, Hard })
        {
            var score = new DuelScore(chart).Apply(0, "MPGOP");
            Assert.Equal(95, score.Hp);
            score = score.Apply(5, "G");
            Assert.Equal(97, score.Hp);
            Assert.Equal(100, score.Apply(6, "PPPPPPPPPP").Hp);
            Assert.Throws<InvalidOperationException>(() => score.Apply(0, "P"));
            Assert.Throws<InvalidOperationException>(() => score.Apply(6, "PX"));
            Assert.Equal(6, score.Count);
        }
    }

    [Fact]
    public void DeathStopsOnlyThatPlayerAndBothDeadDraw()
    {
        var dead = new DuelScore(Hard).Apply(0, new string('P', 180) + new string('M', 20));
        var other = new DuelScore(Easy);
        Assert.True(dead.Done);
        Assert.False(other.Done);
        Assert.Throws<InvalidOperationException>(() => dead.Apply(200, "P"));
        Assert.Throws<InvalidOperationException>(() => DuelScore.Winner(dead, other));
        Assert.Equal(2, DuelScore.Winner(dead, other.Apply(0, new string('O', 100))));
        Assert.Equal(0, DuelScore.Winner(dead, other.Apply(0, new string('M', 20))));
    }

    private sealed class Clock : TimeProvider
    {
        public long Seconds = 100;
        public override long GetTimestamp() => Seconds * TimestampFrequency;
    }

    private readonly Clock _clock = new();
    private readonly DuelRooms _rooms;
    private readonly DuelPeer _a = new(1, "A", [Easy, new DuelChart(2, 6, "Easy", 90, 12000)]);
    private readonly DuelPeer _b = new(2, "B", [Hard]);

    public DuelTests()
    {
        _rooms = new DuelRooms(_clock);
    }

    // 실제 소켓에 전달될 마지막 스냅샷을 검사한다.
    private static JsonElement Last(DuelPeer peer)
    {
        object? last = null;
        while (peer.Messages.TryRead(out var message))
        {
            last = message;
        }
        Assert.NotNull(last);
        return JsonSerializer.SerializeToElement(last, JsonSerializerOptions.Web);
    }

    private void Join()
    {
        _rooms.Handle(_a, new("create", Available: [Easy.Id, "2:6:Easy"]));
        var code = Last(_a).GetProperty("code").GetString();
        _rooms.Handle(_b, new("join", Code: code, Available: [Hard.Id]));
        Assert.Equal(1, Last(_b).GetProperty("songs").GetArrayLength());
    }

    private string Ready()
    {
        _rooms.Handle(_a, new("song", SongId: 1, Revision: 1));
        _rooms.Handle(_a, new("chart", ChartId: Easy.Id, Revision: 2));
        _rooms.Handle(_b, new("chart", ChartId: Hard.Id, Revision: 3));
        _rooms.Handle(_a, new("ready", Ready: true, Revision: 4));
        _rooms.Handle(_b, new("ready", Ready: true, Revision: 4));
        return Last(_b).GetProperty("match").GetString()!;
    }

    private string Start()
    {
        string match = Ready();
        _rooms.Handle(_a, new("loaded", Revision: 4, Match: match, Notes: 100, Media: "same",
            ChartHash: "4E", RivalHash: "6H", SyncMs: -40, Speed: 11));
        Assert.Equal("loading", Last(_a).GetProperty("phase").GetString());
        _rooms.Handle(_b, new("loaded", Revision: 4, Match: match, Notes: 200, Media: "same",
            ChartHash: "6H", RivalHash: "4E"));
        _rooms.Handle(_a, new("ack", Revision: 4, Match: match));
        Assert.Equal("scheduled", Last(_a).GetProperty("phase").GetString());
        _rooms.Handle(_b, new("ack", Revision: 4, Match: match));
        _clock.Seconds += 6;
        return match;
    }

    [Fact]
    public void PermissionsAndRoomCapacity()
    {
        Join();
        var code = Last(_a).GetProperty("code").GetString();
        var third = new DuelPeer(3, "C", [Easy]);
        _rooms.Handle(third, new("join", Code: code, Available: [Easy.Id]));
        Assert.Equal("error", Last(third).GetProperty("type").GetString());
        _rooms.Handle(_b, new("song", SongId: 1, Revision: 1));
        Assert.Equal("error", Last(_b).GetProperty("type").GetString());
        _rooms.Handle(_a, new("song", SongId: 2, Revision: 1));
        Assert.Equal("error", Last(_a).GetProperty("type").GetString());
        _rooms.Handle(_a, new("create", Available: [Easy.Id]));
        Assert.Equal("error", Last(_a).GetProperty("type").GetString());
    }

    [Fact]
    public void ChartChangesClearReadyAndOldConfirmationsAreRejected()
    {
        Join();
        _rooms.Handle(_a, new("song", SongId: 1, Revision: 1));
        _rooms.Handle(_a, new("chart", ChartId: Easy.Id, Revision: 2));
        _rooms.Handle(_a, new("ready", Ready: true, Revision: 3));
        _rooms.Handle(_b, new("chart", ChartId: Hard.Id, Revision: 3));
        var snapshot = Last(_a);
        Assert.False(snapshot.GetProperty("players")[0].GetProperty("ready").GetBoolean());
        _rooms.Handle(_a, new("ready", Ready: true, Revision: 3));
        Assert.Equal("error", Last(_a).GetProperty("type").GetString());
    }

    [Theory]
    [InlineData("v2", "4E")]
    [InlineData("v1", "wrong")]
    public void MismatchedAudioOrRivalChartClosesBeforeScheduling(string media, string rivalHash)
    {
        Join();
        string match = Ready();
        _rooms.Handle(_a, new("loaded", Revision: 4, Match: match, Notes: 100, Media: "v1",
            ChartHash: "4E", RivalHash: "6H"));
        _rooms.Handle(_b, new("loaded", Revision: 4, Match: match, Notes: 200, Media: media,
            ChartHash: "6H", RivalHash: rivalHash));
        Assert.Equal("closed", Last(_a).GetProperty("type").GetString());
        Assert.Equal("closed", Last(_b).GetProperty("type").GetString());
    }

    [Fact]
    public void OnlyOpponentSeesEachEventAndHoldScoresAtTail()
    {
        Join();
        string match = Start();
        _rooms.Handle(_a, new("judge", Revision: 4, Match: match, Events: [new(1, 'H', 20)]));
        Assert.Equal(JsonValueKind.Null, Last(_a).GetProperty("events").ValueKind);
        var snapshot = Last(_b);
        var player = snapshot.GetProperty("players")[0];
        Assert.Equal(-40, player.GetProperty("syncMs").GetInt32());
        Assert.Equal(11, player.GetProperty("speed").GetSingle());
        Assert.Equal(0, player.GetProperty("stats").GetProperty("count").GetInt32());
        Assert.Equal("H", snapshot.GetProperty("events")[0].GetProperty("grade").GetString());
        _rooms.Handle(_a, new("judge", Revision: 4, Match: match,
            Events: [new(2, 'P', 100), new(1, 'M', 300)]));
        snapshot = Last(_b);
        Assert.Equal(2, snapshot.GetProperty("events")[0].GetProperty("note").GetInt32());
        Assert.Equal(300, snapshot.GetProperty("events")[1].GetProperty("atMs").GetInt32());
        var stats = snapshot.GetProperty("players")[0].GetProperty("stats");
        Assert.Equal(2, stats.GetProperty("count").GetInt32());
        Assert.Equal(95, stats.GetProperty("hp").GetInt32());
        _rooms.Handle(_a, new("judge", Revision: 4, Match: match, Offset: 2, Events: [new(1, 'G', 400)]));
        Assert.Equal("error", Last(_a).GetProperty("type").GetString());
        Assert.False(_b.Messages.TryRead(out _));
    }

    [Fact]
    public void InvalidBatchesNeverReachOtherRailOrConsumeValidHits()
    {
        Join();
        string match = Start();
        Last(_b);
        DuelEvent[][] invalid =
        [
            [new(0, 'P', 10), new(100, 'M', 20)],
            [new(0, 'H', 10), new(0, 'H', 10)],
            [new(0, 'M', 10), new(0, 'G', 10)],
            [new(0, 'H', 10), new(1, 'X', 20)]
        ];
        foreach (var batch in invalid)
        {
            _rooms.Handle(_a, new("judge", Revision: 4, Match: match, Events: batch));
            Assert.Equal("error", Last(_a).GetProperty("type").GetString());
            Assert.False(_b.Messages.TryRead(out _));
        }
        _rooms.Handle(_a, new("judge", Revision: 4, Match: match, Events: [new(0, 'H', 10), new(0, 'P', 20)]));
        Assert.Equal(1, Last(_b).GetProperty("players")[0].GetProperty("stats").GetProperty("perfect").GetInt32());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SurvivorKeepsPlayingAndRematchIsIsolated(bool loserLeaves)
    {
        Join();
        string match = Start();
        _rooms.Handle(_a, new("judge", Revision: 4, Match: match,
            Events: Enumerable.Range(0, 20).Select(i => new DuelEvent(i, 'M', i)).ToArray()));
        if (loserLeaves)
        {
            _rooms.Leave(_a);
        }
        Assert.Equal("playing", Last(_b).GetProperty("phase").GetString());
        _clock.Seconds += 14;
        _rooms.Handle(_b, new("judge", Revision: 4, Match: match,
            Events: Enumerable.Range(0, 200).Select(i => new DuelEvent(i, 'P', 70 * i)).ToArray()));
        _rooms.Commit(Assert.Single(_rooms.PendingResults()));
        Assert.Equal(2, Last(_b).GetProperty("winner").GetInt32());
        if (!loserLeaves)
        {
            Assert.Equal(2, Last(_a).GetProperty("winner").GetInt32());
            _rooms.Handle(_a, new("rematch", Revision: 4, Match: match));
            _rooms.Handle(_b, new("rematch", Revision: 4, Match: match));
            var fresh = Last(_a);
            Assert.Equal("lobby", fresh.GetProperty("phase").GetString());
            Assert.Equal(JsonValueKind.Null, fresh.GetProperty("players")[0].GetProperty("stats").ValueKind);
            _rooms.Handle(_a, new("judge", Revision: 4, Match: match, Events: [new(0, 'P', 0)]));
            Assert.Equal("error", Last(_a).GetProperty("type").GetString());
        }
    }

    // 마지막 판정 응답을 잃고 복귀해도 홀드와 점수를 한 번만 반영한다.
    [Fact]
    public void ResumeReplaysOnlyMissingEventsAndRejectsReplacedSocket()
    {
        Join();
        string match = Start();
        var state = Last(_a);
        var request = ResumeRequest(state, 1);
        Assert.NotEqual(request.Ticket, Last(_b).GetProperty("ticket").GetString());
        Assert.False(state.GetProperty("players")[0].TryGetProperty("ticket", out _));
        var head = new DuelCommand("judge", Revision: 4, Match: match, EventOffset: 0, Events: [new(1, 'H', 5)]);
        _rooms.Handle(_a, head);
        Last(_b);
        _rooms.Handle(_a, head);
        Assert.Equal(1, Last(_a).GetProperty("accepted").GetInt32());
        Assert.False(_b.Messages.TryRead(out _));
        _rooms.Handle(_b, head);
        Last(_a);
        _rooms.Disconnect(_a);
        Assert.True(Last(_b).GetProperty("players")[0].GetProperty("until").GetDouble() > _clock.Seconds);
        _clock.Seconds += 14;
        _rooms.Handle(_b, head with { EventOffset = 1, Events = [new(1, 'P', 450)] });
        var fresh = new DuelPeer(1, "A", [Easy]);
        Assert.False(_rooms.TryResume(new DuelPeer(3, "C", [Easy]), request));
        Assert.False(_rooms.TryResume(fresh, request with { Ticket = "wrong" }));
        Assert.False(_rooms.TryResume(fresh, request with { Match = "old" }));
        Assert.False(_rooms.TryResume(fresh, request with { Seen = 3 }));
        Assert.True(_rooms.TryResume(fresh, request));
        Assert.True(fresh.Messages.TryRead(out var item));
        var replay = JsonSerializer.SerializeToElement(item, JsonSerializerOptions.Web);
        Assert.Equal("replay", replay.GetProperty("type").GetString());
        Assert.Equal("P", Assert.Single(replay.GetProperty("events").EnumerateArray()).GetProperty("grade").GetString());
        Assert.Equal(1, Last(fresh).GetProperty("accepted").GetInt32());
        Last(_b);
        _rooms.Disconnect(_a);
        _rooms.Handle(_a, new("forfeit", Match: match, Revision: 4));
        Assert.False(_b.Messages.TryRead(out _));
        var tail = head with { EventOffset = 1, Events = [new(1, 'G', 500)] };
        _rooms.Handle(fresh, tail);
        Assert.Equal(1, Last(_b).GetProperty("players")[0].GetProperty("stats").GetProperty("great").GetInt32());
        _rooms.Handle(fresh, tail);
        Assert.Equal(2, Last(fresh).GetProperty("accepted").GetInt32());
        _rooms.Handle(fresh, tail with { Events = [new(1, 'P', 500)] });
        Assert.Equal("error", Last(fresh).GetProperty("type").GetString());
        Assert.False(_b.Messages.TryRead(out _));
    }

    private static DuelCommand ResumeRequest(JsonElement state, int seen = 0)
    {
        return new("resume", Code: state.GetProperty("code").GetString(), Match: state.GetProperty("match").GetString(),
            Revision: 4, Ticket: state.GetProperty("ticket").GetString(), Seen: seen);
    }

    [Fact]
    public void CountdownCancellationNeverCreatesResult()
    {
        Join();
        Start();
        _clock.Seconds--;
        _rooms.Disconnect(_a);
        Assert.Equal("closed", Last(_b).GetProperty("type").GetString());
        _clock.Seconds += 100;
        _rooms.Tick();
        Assert.Empty(_rooms.PendingResults());
    }

    // 15초 만료 직후의 복귀 요청도 타이머 실행 순서와 무관하게 거절해야 한다.
    [Fact]
    public void GraceExpiresAndOnlyThatSeatLoses()
    {
        Join();
        Start();
        var cmd = ResumeRequest(Last(_a));
        _rooms.Disconnect(_a);
        _clock.Seconds += 15;
        Assert.False(_rooms.TryResume(new(1, "A", [Easy]), cmd));
        var result = Assert.Single(_rooms.PendingResults());
        Assert.Equal("disconnected", result.Reason);
        Assert.Equal(2, result.Winner);
        _rooms.Commit(result);
        Assert.True(Last(_b).GetProperty("players")[0].GetProperty("left").GetBoolean());
    }

    [Fact]
    public void BothDisconnectedExpireWithoutAnyActiveSocket()
    {
        Join();
        Start();
        _rooms.Disconnect(_a);
        _clock.Seconds += 3;
        _rooms.Disconnect(_b);
        _clock.Seconds += 12;
        _rooms.Tick();
        Assert.Empty(_rooms.PendingResults());
        _clock.Seconds += 3;
        _rooms.Tick();
        var result = Assert.Single(_rooms.PendingResults());
        Assert.Equal(0, result.Winner);
        _rooms.Commit(result);
        Assert.Empty(_rooms.PendingResults());
        var replacement = new DuelPeer(1, "A", [Easy]);
        _rooms.Handle(replacement, new("create", Available: [Easy.Id]));
        Assert.Equal("lobby", Last(replacement).GetProperty("phase").GetString());
    }

    [Fact]
    public void ForfeitAndDuplicateResultsCannotChangeWinnerOrRevealPrivateData()
    {
        Join();
        string match = Start();
        var cmd = new DuelCommand("forfeit", Revision: 4, Match: match);
        _rooms.Handle(_b, cmd);
        _rooms.Handle(_a, cmd);
        var pending = Assert.Single(_rooms.PendingResults());
        Assert.Equal("saving", Last(_a).GetProperty("phase").GetString());
        Assert.Equal(1, pending.Winner);
        Assert.Equal("forfeit", pending.Reason);
        _rooms.Handle(_b, new("judge", Revision: 4, Match: match, Events: [new(1, 'P', 100)]));
        Assert.Same(pending, Assert.Single(_rooms.PendingResults()));
        _rooms.Commit(pending);
        Last(_a);
        Last(_b);
        _rooms.Commit(pending);
        _rooms.Handle(_b, cmd);
        Assert.False(_a.Messages.TryRead(out _));
        Assert.Equal(1, Last(_b).GetProperty("winner").GetInt32());
        Assert.Null(pending.Restore(3));
        var restored = JsonSerializer.SerializeToElement(pending.Restore(2), JsonSerializerOptions.Web);
        Assert.Equal(2, restored.GetProperty("seat").GetInt32());
        Assert.True(restored.GetProperty("archived").GetBoolean());
        Assert.DoesNotContain("ticket", restored.ToString());
    }

    // 이전 소켓의 종료 신호가 늦게 오는 경우에도 새 연결의 점수와 유예를 건드리지 않는다.
    [Fact]
    public void ReplacementSocketOwnsSeatBeforeOldFinallyRuns()
    {
        Join();
        string match = Start();
        var request = ResumeRequest(Last(_a));
        var fresh = new DuelPeer(1, "A", [Easy]);
        Assert.True(_rooms.TryResume(fresh, request));
        Last(_b);
        _rooms.Disconnect(_a);
        _rooms.Handle(_a, new("forfeit", Revision: 4, Match: match));
        Assert.False(_b.Messages.TryRead(out _));
        _rooms.Handle(fresh, new("judge", Revision: 4, Match: match, Events: [new(3, 'P', 30)]));
        var player = Last(_b).GetProperty("players")[0];
        Assert.Equal(0, player.GetProperty("until").GetDouble());
        Assert.Equal(1, player.GetProperty("stats").GetProperty("perfect").GetInt32());
    }

    [Fact]
    public void DisconnectAfterDeathCannotShortenOpponentsSong()
    {
        Join();
        string match = Start();
        _rooms.Handle(_a, new("judge", Revision: 4, Match: match,
            Events: Enumerable.Range(0, 20).Select(i => new DuelEvent(i, 'M', i)).ToArray()));
        _rooms.Disconnect(_a);
        _clock.Seconds += 16;
        _rooms.Tick();
        Assert.Equal("playing", Last(_b).GetProperty("phase").GetString());
        Assert.Empty(_rooms.PendingResults());
        _rooms.Handle(_b, new("judge", Revision: 4, Match: match,
            Events: Enumerable.Range(0, 200).Select(i => new DuelEvent(i, 'G', 70 * i)).ToArray()));
        var final = Assert.Single(_rooms.PendingResults());
        Assert.Equal(2, final.Winner);
        Assert.Equal("finished", final.Reason);
    }

    [Fact]
    public void SavedResultSurvivesMissedNotificationAndFreshConnection()
    {
        Join();
        string match = Start();
        var resume = ResumeRequest(Last(_b));
        _rooms.Disconnect(_b);
        _rooms.Handle(_a, new("forfeit", Revision: 4, Match: match));
        var record = Assert.Single(_rooms.PendingResults());
        _rooms.Commit(record);
        var fresh = new DuelPeer(2, "B", [Hard]);
        Assert.True(_rooms.TryResume(fresh, resume));
        Assert.Equal(2, Last(fresh).GetProperty("winner").GetInt32());
        _rooms.Leave(fresh);
        _rooms.Leave(_a);
        var next = new DuelPeer(2, "B", [Hard]);
        Assert.False(_rooms.TryResume(next, resume));
        next.ReplyWithArchive(record);
        Assert.Equal("forfeit", Last(next).GetProperty("reason").GetString());
        var stranger = new DuelPeer(3, "C", [Hard]);
        stranger.ReplyWithArchive(record);
        Assert.Equal("closed", Last(stranger).GetProperty("type").GetString());
    }

    [Fact]
    public void LoadingDeadlineIsVoidBeforeStart()
    {
        Join();
        Ready();
        _clock.Seconds += 45;
        _rooms.Tick();
        Assert.Equal("closed", Last(_b).GetProperty("type").GetString());
        Assert.Empty(_rooms.PendingResults());
    }

    [Fact]
    public void PlayingDeadlineIsFinalizedOnlyOnce()
    {
        Join();
        Start();
        _clock.Seconds += 45;
        _rooms.Tick();
        _rooms.Tick();
        var pending = Assert.Single(_rooms.PendingResults());
        Assert.Equal(0, pending.Winner);
        Assert.Equal("timeout", pending.Reason);
        _rooms.Commit(pending);
        _rooms.Tick();
        Assert.Empty(_rooms.PendingResults());
    }
}
