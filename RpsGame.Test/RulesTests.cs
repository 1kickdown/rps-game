using RpsGame.Game;
using Xunit;

namespace RpsGame.Test;

public class RulesTests
{
    [Fact]
    public void ClassicSet_MatchesRockScissorsPaper()
    {
        const int Rock = 0, Scissors = 1, Paper = 2;
        const int MoveCount = 3;

        Assert.Equal(Outcome.Win, Rules.Judge(Rock, Scissors, MoveCount));
        Assert.Equal(Outcome.Win, Rules.Judge(Scissors, Paper, MoveCount));
        Assert.Equal(Outcome.Win, Rules.Judge(Paper, Rock, MoveCount));

        Assert.Equal(Outcome.Lose, Rules.Judge(Scissors, Rock, MoveCount));
        Assert.Equal(Outcome.Lose, Rules.Judge(Paper, Scissors, MoveCount));
        Assert.Equal(Outcome.Lose, Rules.Judge(Rock, Paper, MoveCount));

        Assert.Equal(Outcome.Draw, Rules.Judge(Scissors, Scissors, MoveCount));
    }
    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(101)]
    public void AnyOddCount_EachMoveBeatsHalfAndLosesToHalf(int moveCount)
    {
        int halfOfOthers = (moveCount - 1) / 2;
        var moves = Enumerable.Range(0, moveCount).ToList();

        foreach (int player in moves)
        {
            Assert.Equal(halfOfOthers, moves.Count(c => Rules.Judge(player, c, moveCount) == Outcome.Win));
            Assert.Equal(halfOfOthers, moves.Count(c => Rules.Judge(player, c, moveCount) == Outcome.Lose));
            Assert.Equal(new[] { player }, moves.Where(c => Rules.Judge(player, c, moveCount) == Outcome.Draw));

            foreach (int computer in moves)
            {
                bool playerWins = Rules.Judge(player, computer, moveCount) == Outcome.Win;
                bool computerLoses = Rules.Judge(computer, player, moveCount) == Outcome.Lose;
                Assert.Equal(playerWins, computerLoses);
            }
        }
    }
}