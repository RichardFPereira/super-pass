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
        Assert.Equal(2, wordBank.Words.Count);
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
        Assert.Equal(2, wordBank.Words.Count);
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
    [InlineData("-", "Casa")]
    [InlineData("---", "Casa")]
    [InlineData("3D", "Casa")]
    [InlineData("caixa azul", "Casa")]
    [InlineData("caixa\tazul", "Casa")]
    [InlineData("d'água", "Casa")]
    [InlineData("caixa d'água", "Casa")]
    [InlineData("\"casa\"", "Casa")]
    [InlineData("мир", "Casa")]
    // Combining acute accent (U+0301) after "o": shows as "av\u00f3" in test output, but the mark is not a letter (W5).
    [InlineData("avo\u0301", "Casa")]
    public void Constructor_WithInvalidTextAndValidText_CreatesBankWithValid(string textOne, string textTwo)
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
    public void Constructor_WithPrecomposedAndCombiningAccent_CreatesBankWithPrecomposedOnly()
    {
        // Arrange
        var wordList = new List<string> { "av\u00F3", "avo\u0301" };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Single(wordBank.Words);
        Assert.Contains(wordBank.Words, word => word.Text == "av\u00F3");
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

    [Theory]
    [InlineData("guarda-chuva", "pé-de-moleque")]
    [InlineData("maçã", "avô")]

    public void Constructor_WithValidText_CreatesBank(string textOne, string textTwo)
    {
        // Act
        var wordBank = new WordBank(new List<string> { textOne, textTwo });

        // Assert
        Assert.Contains(wordBank.Words, word => word.Text == textOne);
        Assert.Contains(wordBank.Words, word => word.Text == textTwo);
        Assert.Equal(2, wordBank.Words.Count);

    }

    [Fact]
    public void Constructor_WithSurroundingHyphens_CreatesBankWithHyphenTrimmed()
    {
        // Arrange
        var textOne = "guarda-";
        var textTwo = "-chuva";

        // Act
        var wordBank = new WordBank(new List<string> { textOne, textTwo });

        // Assert
        Assert.Contains(wordBank.Words, word => word.Text == "guarda");
        Assert.Contains(wordBank.Words, word => word.Text == "chuva");
        Assert.Equal(2, wordBank.Words.Count);
    }

    [Theory]
    [InlineData("guarda--chuva")]
    [InlineData("guarda---chuva")]
    public void Constructor_WithRepeatedHyphens_CreatesBankWithOne(string text)
    {
        // Act
        var wordBank = new WordBank(new List<string> { text });

        // Assert
        Assert.Contains(wordBank.Words, word => word.Text == "guarda-chuva");
        Assert.Single(wordBank.Words);
    }

    [Fact]
    public void Constructor_WithSameWordAfterCleaning_CreatesBankWithOne()
    {
        // Arrange
        var wordList = new List<string> { "Guarda--chuva", "guarda-chuva" };

        // Act
        var wordBank = new WordBank(wordList);

        // Assert
        Assert.Single(wordBank.Words);
        Assert.Contains(wordBank.Words, word => word.Text == "Guarda-chuva");
    }
}
