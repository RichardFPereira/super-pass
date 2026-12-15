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
        var texts = CreateTexts(40);
        var wordBank = new WordBank(texts);

        // Act
        var match = new Match(pairA, pairB, wordBank);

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
        var texts = CreateTexts(40);
        var wordBank = new WordBank(texts);

        // Act
        var act = () => new Match(pairA, pairB, wordBank);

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
        var texts = CreateTexts(40);
        var wordBank = new WordBank(texts);

        // Act
        var act = () => new Match(pairA!, pairB!, wordBank);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Theory]
    [InlineData(40)]
    [InlineData(41)]
    public void Constructor_WithFortyOrMoreWords_MatchStarts(int count)
    {
        // Arrange
        var pairA = new Pair("Super Couple");
        var pairB = new Pair("The Rivals");
        var texts = CreateTexts(count);
        var wordBank = new WordBank(texts);

        // Act
        var match = new Match(pairA, pairB, wordBank);

        // Assert
        Assert.Same(pairA, match.PairA);
        Assert.Same(pairB, match.PairB);
    }

    [Theory]
    [InlineData(39)]
    [InlineData(0)]
    public void Constructor_WithLessThanFortyWords_Throws(int count)
    {
        // Arrange
        var pairA = new Pair("Super Couple");
        var pairB = new Pair("The Rivals");
        var texts = CreateTexts(count);
        var wordBank = new WordBank(texts);

        // Act
        var act = () => new Match(pairA, pairB, wordBank);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithMissingWordBank_Throws()
    {
        // Arrange
        var pairA = new Pair("Super Couple");
        var pairB = new Pair("The Rivals");

        // Act
        var act = () => new Match(pairA, pairB, null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Constructor_WithInvalidAndDuplicateWords_Throws()
    {
        // Arrange
        var pairA = new Pair("Super Couple");
        var pairB = new Pair("The Rivals");
        var texts = CreateTexts(37);
        texts.Add("3D");
        texts.Add("casa");
        texts.Add("Casa");
        var wordBank = new WordBank(texts);

        // Act
        var act = () => new Match(pairA, pairB, wordBank);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    private static List<string> CreateTexts(int count)
    {
        var texts = Enumerable.Range(0, count)
                    .Select(l => $"{(char)('a' + l / 26)}{(char)('a' + l % 26)}")
                    .ToList();
        return texts;
    }
}
