namespace SuperPass.Domain.Tests;

public class RoundTests
{
    [Fact]
    public void Constructor_WithFiveValidWords_ShowsFirstWordAndZeroPoints()
    {
        // Arrange
        var words = GetWords();

        // Act
        var round = new Round(words);

        // Assert
        Assert.Equal("A", round.CurrentWord);
        Assert.Equal(0, round.Points);
    }

    [Fact]
    public void Hit_OnNewRound_ShowsNextWordAndOnePoint()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);

        // Act
        round.Hit();

        // Assert
        Assert.Equal("B", round.CurrentWord);
        Assert.Equal(1, round.Points);
    }

    [Fact]
    public void Skip_OnNewRound_ShowsNextWordAndZeroPoints()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);

        // Act
        round.Skip();

        // Assert
        Assert.Equal("B", round.CurrentWord);
        Assert.Equal(0, round.Points);
    }

    [Fact]
    public void Hit_OnNewRound_RemovesWordFromQueue()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);

        // Act
        round.Hit();

        // Assert
        foreach (var expectedWord in new[] { "B", "C", "D", "E" })
        {
            Assert.Equal(expectedWord, round.CurrentWord);
            round.Hit();
        }

        Assert.True(round.HasEnded);
    }

    [Fact]
    public void Skip_OnNewRound_MovesWordToEndOfQueue()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);

        // Act
        round.Skip();

        // Assert
        foreach (var expectedWord in new[] { "B", "C", "D", "E", "A" })
        {
            Assert.Equal(expectedWord, round.CurrentWord);
            round.Hit();
        }

        Assert.True(round.HasEnded);
    }

    [Fact]
    public void Skip_OnNewRoundTappedFiveTimes_ShowsFirstWordAgainAndZeroPoints()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);

        // Act
        for (int i = 0; i < 5; i++)
            round.Skip();

        // Assert
        Assert.Equal("A", round.CurrentWord);
        Assert.Equal(0, round.Points);
        Assert.False(round.HasEnded);
    }

    [Fact]
    public void SkipAndHit_OnNewRoundOneSkipAndFourHits_ShowsFirstWordAgainAndFourPoints()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);

        // Act
        round.Skip();
        for (int i = 0; i < 4; i++)
            round.Hit();

        // Assert
        Assert.Equal("A", round.CurrentWord);
        Assert.Equal(4, round.Points);
        Assert.False(round.HasEnded);
    }

    [Fact]
    public void Hit_OnNewRoundFiveHits_EndsRoundWithFivePoints()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);

        // Act
        for (int i = 0; i < 5; i++)
            round.Hit();

        // Assert
        Assert.Null(round.CurrentWord);
        Assert.Equal(5, round.Points);
        Assert.True(round.HasEnded);
    }

    [Fact]
    public void Hit_OnEndedRound_ThrowsAndKeepsPoints()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);
        for (int i = 0; i < 5; i++)
            round.Hit();

        // Act
        var act = () => round.Hit();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(5, round.Points);
    }

    [Fact]
    public void Skip_OnEndedRound_ThrowsAndKeepsPoints()
    {
        // Arrange
        var words = GetWords();
        var round = new Round(words);
        for (int i = 0; i < 5; i++)
            round.Hit();

        // Act
        var act = () => round.Skip();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(5, round.Points);
    }

    [Fact]
    public void Constructor_WithFourValidWords_Throws()
    {
        // Arrange
        var words = GetWords();
        words.RemoveAt(words.Count - 1);

        // Act
        var act = () => new Round(words);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithSixValidWords_Throws()
    {
        // Arrange
        var words = GetWords();
        words.Add(new Word("F"));

        // Act
        var act = () => new Round(words);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData("A", "A")]
    [InlineData("Casa", "casa")]
    public void Constructor_WithSameWordTwice_Throws(string wordOne, string wordTwo)
    {
        // Arrange
        var words = GetWords();
        words.RemoveAt(words.Count - 1);
        words.RemoveAt(words.Count - 1);
        words.Add(new Word(wordOne));
        words.Add(new Word(wordTwo));

        // Act
        var act = () => new Round(words);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithNullQueue_Throws()
    {
        // Act
        var act = () => new Round(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Constructor_WithAnyNullWord_Throws()
    {
        // Arrange
        var words = GetWords();
        words.RemoveAt(words.Count - 1);
        words.Add(null!);

        // Act
        var act = () => new Round(words);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    private static List<Word> GetWords()
    {
        var words = new List<Word> { new Word("A"), new Word("B"), new Word("C"), new Word("D"), new Word("E") };
        return words;
    }
}
