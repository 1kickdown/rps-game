using RpsGame.Game;
using Xunit;

namespace RpsGame.Test;

public class RoundStoreTests
{
    private sealed class ManualTimeProvider : TimeProvider
    {
        private DateTimeOffset now = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan span) => now += span;
    }

    private static readonly Round SampleRound = new(new[] { "Rock", "Scissors", "Paper" }, 1, "key");

    [Fact]
    public void Take_ReturnsAddedRound_OnlyOnce()
    {
        var store = new RoundStore(new ManualTimeProvider());
        string id = store.Add(SampleRound);

        Assert.Equal(SampleRound, store.Take(id));
        Assert.Null(store.Take(id));
    }

    [Fact]
    public void Take_UnknownId_ReturnsNull()
    {
        var store = new RoundStore(new ManualTimeProvider());

        Assert.Null(store.Take("does-not-exist"));
    }

    [Fact]
    public void Add_GivesDifferentIdsToDifferentRounds()
    {
        var store = new RoundStore(new ManualTimeProvider());

        Assert.NotEqual(store.Add(SampleRound), store.Add(SampleRound));
    }

    [Fact]
    public void Take_JustBeforeLifetimeEnds_StillReturnsRound()
    {
        var time = new ManualTimeProvider();
        var store = new RoundStore(time);
        string id = store.Add(SampleRound);

        time.Advance(RoundStore.Lifetime - TimeSpan.FromSeconds(1));

        Assert.Equal(SampleRound, store.Take(id));
    }

    [Fact]
    public void Take_AfterLifetime_ReturnsNull()
    {
        var time = new ManualTimeProvider();
        var store = new RoundStore(time);
        string id = store.Add(SampleRound);

        time.Advance(RoundStore.Lifetime + TimeSpan.FromSeconds(1));

        Assert.Null(store.Take(id));
    }
}