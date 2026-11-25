namespace SuperPass.Domain.Tests;

public class WordBankTests
{
    [Fact]
    public void Constructor_WithTwoWords_CreatesBankWithBoth()
    {
        // Arrange
        var wordList = new List<string> { "Casa", "Praia" };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Contains(wordBank.Words, word => word.Text == "Casa");
        Assert.Contains(wordBank.Words, word => word.Text == "Praia");
        Assert.Equal(2, wordBank.Words.Count());
    }

    [Fact]
    public void Constructor_WithSameWordTwice_CreatesBankWithOne()
    {
        // Arrange
        var wordList = new List<string> { "Casa", "Casa" };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Single(wordBank.Words);
        Assert.Contains(wordBank.Words, word => word.Text == "Casa");
    }

    [Theory]
    [InlineData("casa", "Casa")]
    [InlineData("Casa", "casa")]
    public void Constructor_WithOnlyLetterCaseDifferent_CreatesBankWithFirst(string firstWord, string secondWord)
    {
        // Arrange
        var wordList = new List<string> { firstWord, secondWord };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Single(wordBank.Words);
        Assert.Contains(wordBank.Words, word => word.Text == firstWord);
    }

    [Fact]
    public void Constructor_WithOnlySurroundingSpacesDiffers_CreatesBankWithFirst()
    {
        // Arrange
        var wordList = new List<string> { "Casa", "Casa " };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Single(wordBank.Words);
        Assert.Contains(wordBank.Words, word => word.Text == "Casa");
    }

    [Fact]
    public void Constructor_WithOnlyAccentDifferent_CreatesBankWithBoth()
    {
        // Arrange
        var wordList = new List<string> { "avô", "avó" };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Contains(wordBank.Words, word => word.Text == "avô");
        Assert.Contains(wordBank.Words, word => word.Text == "avó");
        Assert.Equal(2, wordBank.Words.Count());
    }

    [Theory]
    [InlineData("\nCasa")]
    [InlineData("   Casa")]
    [InlineData("Casa\t")]
    public void Constructor_WithSurroundingSpaces_CreatesBank(string text)
    {
        // Arrange
        var wordList = new List<string> { text };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Contains(wordBank.Words, word => word.Text == "Casa");
    }

    [Theory]
    [InlineData("", "Casa")]
    [InlineData("   ", "Casa")]
    [InlineData("\t", "Casa")]
    public void Constructor_WithEmptyTextAndValidText_CreatesBankWithValid(string textOne, string textTwo)
    {
        // Arrange
        var wordList = new List<string> { textOne, textTwo };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Single(wordBank.Words);
        Assert.Contains(wordBank.Words, word => word.Text == "Casa");
    }

    [Fact]
    public void Constructor_WithNullTextAndValidText_CreatesBankWithValid()
    {
        // Arrange
        var wordList = new List<string?> { null, "Casa" };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Single(wordBank.Words);
        Assert.Contains(wordBank.Words, word => word.Text == "Casa");
    }

    [Fact]
    public void Constructor_WithNullList_Throws()
    {
        // Arrange
        List<string> wordList = null!;

        // Act
        var act = () => new WordBank(wordList);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}