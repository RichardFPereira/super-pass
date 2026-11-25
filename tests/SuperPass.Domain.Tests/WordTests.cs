namespace SuperPass.Domain.Tests;

public class WordTests
{
    [Fact]
    public void Constructor_WithValidWord_Creates()
    {
        // Arrange
        var validWord = "Casa";

        // Act
        var word = new Word(validWord);

        // Assert
        Assert.Equal(validWord, word.Text);
    }

    [Fact]
    public void Constructor_WithNullText_Throws()
    {
        // Arrange
        string? nullText = null;

        // Act
        var act = () => new Word(nullText!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Constructor_WithMissingWord_Throws(string invalidText)
    {
        // Act
        var act = () => new Word(invalidText);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData("\nCasa")]
    [InlineData("   Casa")]
    [InlineData("Casa\t")]
    public void Constructor_WithSurroundingWhiteSpaces_TrimsText(string text)
    {
        // Act
        var word = new Word(text);

        // Assert
        Assert.Equal("Casa", word.Text);
    }

    [Fact]
    public void TryCreate_WithValidText_CreatesWord()
    {
        // Arrange
        var text = "Casa";

        // Act
        var isValid = Word.TryCreate(text, out Word? validWord);

        // Assert
        Assert.True(isValid);
        Assert.NotNull(validWord);
        Assert.Equal(text, validWord.Text);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData(null)]
    public void TryCreate_WithMissingWord_ReturnsFalseAndNullWord(string? invalidText)
    {
        // Act
        var isValid = Word.TryCreate(invalidText, out var result);

        // Assert
        Assert.False(isValid);
        Assert.Null(result);
    }
}