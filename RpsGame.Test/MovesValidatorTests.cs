using RpsGame.Game;
using Xunit;

namespace RpsGame.Test;

public class MovesValidatorTests
{
    private static string[] Names(string commaSeparated) => commaSeparated.Split(',');

    [Theory]
    [InlineData("Rock,Scissors,Paper")]
    [InlineData("A,B,C,D,E")]
    [InlineData("  Rock ,Scissors,Paper")]
    public void ValidList_ReturnsNull(string moves)
    {
        Assert.Null(MovesValidator.Validate(Names(moves)));
    }

    [Fact]
    public void Null_IsRejected()
    {
        Assert.NotNull(MovesValidator.Validate(null));
    }

    [Theory]
    [InlineData("Rock,Paper")]
    [InlineData("Rock")]
    [InlineData("Rock,Scissors,Paper,Lizard")]
    public void TooFewOrEvenCount_IsRejected(string moves)
    {
        Assert.NotNull(MovesValidator.Validate(Names(moves)));
    }

    [Theory]
    [InlineData("Rock,rock,Paper")]
    [InlineData("Rock, rock ,Paper")]
    [InlineData("Огонь,огонь,Paper")]
    public void Duplicates_IgnoringCaseAndSpaces_AreRejected(string moves)
    {
        Assert.NotNull(MovesValidator.Validate(Names(moves)));
    }

    [Theory]
    [InlineData("Rock,,Paper")]
    [InlineData("Rock,   ,Paper")]
    public void EmptyOrBlankName_IsRejected(string moves)
    {
        Assert.NotNull(MovesValidator.Validate(Names(moves)));
    }

    [Fact]
    public void NullName_IsRejected_NotACrash()
    {
        Assert.NotNull(MovesValidator.Validate(new[] { "Rock", null!, "Paper" }));
    }

    [Fact]
    public void NameAtMaxLength_IsAccepted_AndOneLongerIsRejected()
    {
        string longest = new('x', MovesValidator.MaxNameLength);
        string tooLong = new('x', MovesValidator.MaxNameLength + 1);

        Assert.Null(MovesValidator.Validate(new[] { longest, "B", "C" }));
        Assert.NotNull(MovesValidator.Validate(new[] { tooLong, "B", "C" }));
    }

    [Fact]
    public void LargeOddListOfUniqueNames_IsAccepted()
    {
        var moves = Enumerable.Range(0, 101).Select(i => $"Move {i}").ToList();

        Assert.Null(MovesValidator.Validate(moves));
    }

    [Fact]
    public void ErrorText_IsNotEmpty()
    {
        string? error = MovesValidator.Validate(new[] { "Rock", "Paper" });

        Assert.False(string.IsNullOrWhiteSpace(error));
    }
}