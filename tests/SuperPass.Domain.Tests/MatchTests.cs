namespace SuperPass.Domain.Tests;

public class MatchTests
{
    [Theory]
    [InlineData("Super Couple", "The Rivals")]
    [InlineData("Avô", "Avó")]
    public void Constructor_WithTwoPairs_MatchExistsWithTwoPairs(string nameA, string nameB)
    {
        // Arrange
        var pairA = new Pair(nameA);
        var pairB = new Pair(nameB);

        // Act
        var match = new Match(pairA, pairB);

        // Assert
        Assert.Same(pairA, match.PairA);
        Assert.Same(pairB, match.PairB);
    }

    [Theory]
    [InlineData("Super Couple", "Super Couple")]
    [InlineData("Super Couple", "   Super Couple\t")]
    [InlineData("super Couple", "Super cOUPLE")]
    public void Constructor_WithSameNamePairs_Throws(string nameA, string nameB)
    {
        // Arrange
        var pairA = new Pair(nameA);
        var pairB = new Pair(nameB);

        // Act
        var act = () => new Match(pairA, pairB);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData("Super Couple", null)]
    [InlineData(null, "Super Couple")]
    [InlineData(null, null)]
    public void Constructor_WithMissingPair_Throws(string? nameA, string? nameB)
    {
        // Arrange
        Pair? pairA = nameA == null ? null : new Pair(nameA);
        Pair? pairB = nameB == null ? null : new Pair(nameB);

        // Act
        var act = () => new Match(pairA!, pairB!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
