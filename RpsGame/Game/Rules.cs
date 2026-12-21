namespace RpsGame.Game;

public enum Outcome {Draw, Win, Lose}

public static class Rules
{
    public const int MinMoves = 3;

    public static Outcome Judge(int player, int computer, int moveCount)
    {
        int distance = (computer - player + moveCount) % moveCount;
        int halfOfOthers = (moveCount - 1) / 2;

        if (distance == 0)
        {
            return Outcome.Draw;
        } 

        return distance <= halfOfOthers ? Outcome.Win : Outcome.Lose;
    }
}