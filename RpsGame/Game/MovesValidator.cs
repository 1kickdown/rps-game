namespace RpsGame.Game;

public static class MovesValidator
{
    public const int MaxNameLength = 24;

    public static string? Validate(IReadOnlyList<string>? moves)
    {
        if (moves is null || moves.Count < Rules.MinMoves)
        {
            return $"At least {Rules.MinMoves} moves are required.";
        }
        if (moves.Count % 2 == 0)
        {
            return "The number of moves must be odd.";
        }

        var seen = new HashSet<string> (StringComparer.OrdinalIgnoreCase);
        foreach (string raw in moves)
        {
            string name = raw?.Trim() ?? string.Empty;
            if (name.Length == 0){
                return "Move names cannot be empty.";
            }
            if (name.Length > MaxNameLength){
                return $"Move names cannot be longer than {MaxNameLength} characters.";
            }
            if (!seen.Add(name)){
                return $"Duplicate move name: {name}.";
            }
        }
        return null;
    }
}