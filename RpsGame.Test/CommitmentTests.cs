using System.Text.RegularExpressions;
using RpsGame.Game;
using Xunit;

namespace RpsGame.Test;

public class CommitmentTests
{
    private static readonly string SampleKey = new('a', Commitment.KeyBytes * 2);

    [Fact]
    public void Sign_MatchesRfc4231TestCase2()
    {
        string hmac = Commitment.Sign("4a656665", "what do ya want for nothing?");

        Assert.Equal("5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3843", hmac);
    }

    [Fact]
    public void Sign_LatinMove_ReturnsKnownValue()
    {
        Assert.Equal(
            "62849b01b84528c07ef6a0f738f7629775f853007d9cf6d0f26760f933052237",
            Commitment.Sign(SampleKey, "Rock"));
    }

    [Fact]
    public void Sign_NonLatinMove_UsesUtf8()
    {
        Assert.Equal(
            "7d2343750a86df6e55dbbdca6c14e605b978f49145739d05ef642a3da41e469d",
            Commitment.Sign(SampleKey, "Огонь"));
    }

    [Fact]
    public void NewKey_IsLowercaseHexOfFullLength()
    {
        string key = Commitment.NewKey();

        Assert.Matches(new Regex("^[0-9a-f]{64}$"), key);
    }

    [Fact]
    public void NewKey_DiffersBetweenCalls()
    {
        Assert.NotEqual(Commitment.NewKey(), Commitment.NewKey());
    }
}