using System.Collections.Concurrent;

namespace RpsGame.Game;

public sealed record Round(IReadOnlyList<string> Moves, int ComputerIndex, string Key);

public sealed class RoundStore(TimeProvider time)
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private readonly ConcurrentDictionary<string, (Round Round, DateTimeOffset Expires)> rounds = new();

    public string Add(Round round)
    {
        RemoveExpired();
        string id = Guid.NewGuid().ToString("N");
        rounds[id] = (round, time.GetUtcNow() + Lifetime);
        return id;
    }

    public Round? Take(string id)
    {
        RemoveExpired();
        return rounds.TryRemove(id, out var entry) ? entry.Round : null;
    }

    private void RemoveExpired()
    {
        DateTimeOffset now = time.GetUtcNow();
        foreach (var pair in rounds)
            if (pair.Value.Expires <= now)
                rounds.TryRemove(pair.Key, out _);
    }
}