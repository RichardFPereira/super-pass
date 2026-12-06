namespace SuperPass.Domain.Tests;

public class WordTests
{
    [Theory]
    [InlineData("casa")]
    [InlineData("maçã")]
    [InlineData("avô")]
    [InlineData("pé-de-moleque")]
    [InlineData("AÇÃO")]
    [InlineData("mañana")]
    public void Constructor_WithValidWord_Creates(string text)
    {

        // Act
        var word = new Word(text);

        // Assert
        Assert.Equal(text, word.Text);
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
    [InlineData("-")]
    [InlineData("---")]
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
    public void Constructor_WithSurroundingHyphens_TrimsText()
    {
        // Arrange
        var text = "-Casa";

        // Act
        var word = new Word(text);

        // Assert
        Assert.Equal("Casa", word.Text);
    }

    [Theory]
    [InlineData("guarda--chuva")]
    [InlineData("guarda---chuva")]
    public void Constructor_WithRepeatedHyphens_CreatesWordWithOne(string text)
    {
        // Act
        var validWord = new Word(text);

        // Assert
        Assert.Equal("guarda-chuva", validWord.Text);
    }

    [Theory]
    [InlineData("3D")]
    [InlineData("caixa azul")]
    [InlineData("caixa\tazul")]
    [InlineData("d'água")]
    [InlineData("caixa d'água")]
    [InlineData("\"casa\"")]
    [InlineData("мир")]
    [InlineData("ª")]
    [InlineData("º")]
    [InlineData("\u01C3")]
    public void Constructor_WithInvalidCharacters_Throws(string text)
    {
        // Act
        var act = () => new Word(text);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData("casa")]
    [InlineData("maçã")]
    [InlineData("avô")]
    [InlineData("pé-de-moleque")]
    [InlineData("AÇÃO")]
    [InlineData("mañana")]
    public void TryCreate_WithValidText_CreatesWord(string text)
    {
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
    [InlineData("-")]
    [InlineData("---")]
    public void TryCreate_WithMissingWord_ReturnsFalseAndNullWord(string? invalidText)
    {
        // Act
        var isValid = Word.TryCreate(invalidText, out var result);

        // Assert
        Assert.False(isValid);
        Assert.Null(result);
    }

    [Theory]
    [InlineData("-Casa")]
    [InlineData("Casa-")]
    [InlineData("-Casa-")]
    [InlineData("--Casa")]
    [InlineData(" -Casa ")]
    public void TryCreate_WithSurroundingHyphens_TrimsText(string text)
    {
        // Act
        var isValid = Word.TryCreate(text, out Word? validWord);

        // Assert
        Assert.True(isValid);
        Assert.NotNull(validWord);
        Assert.Equal("Casa", validWord.Text);
    }

    [Theory]
    [InlineData("guarda--chuva")]
    [InlineData("guarda---chuva")]
    public void TryCreate_WithRepeatedHyphens_CreatesWordWithOne(string text)
    {
        // Act
        var isValid = Word.TryCreate(text, out Word? validWord);

        // Assert
        Assert.True(isValid);
        Assert.NotNull(validWord);
        Assert.Equal("guarda-chuva", validWord.Text);
    }

    [Theory]
    [InlineData("3D")]
    [InlineData("caixa azul")]
    [InlineData("caixa\tazul")]
    [InlineData("d'água")]
    [InlineData("caixa d'água")]
    [InlineData("\"casa\"")]
    [InlineData("мир")]
    [InlineData("ª")]
    [InlineData("º")]
    [InlineData("\u01C3")]
    public void TryCreate_WithInvalidCharacters_ReturnsFalseAndNullWord(string? text)
    {
        // Act
        var isValid = Word.TryCreate(text, out Word? word);

        // Assert
        Assert.False(isValid);
        Assert.Null(word);
    }
}
