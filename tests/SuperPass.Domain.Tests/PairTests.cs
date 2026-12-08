namespace SuperPass.Domain.Tests;

public class PairTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Constructor_WithEmptyName_Throws(string invalidName)
    {
        // Act
        var act = () => new Pair(invalidName);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithMissingName_Throws()
    {
        // Arrange
        string? invalidName = null;

        // Act
        var act = () => new Pair(invalidName!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Constructor_WithValidName_SetsName()
    {
        // Arrange
        var validName = "The Couple";

        // Act
        var pair = new Pair(validName);

        // Assert
        Assert.Equal(validName, pair.Name);
    }

    [Theory]
    [InlineData("\nSuper Couple")]
    [InlineData("  Super Couple")]
    [InlineData("Super Couple\t")]
    public void Constructor_WithSurroundingWhitespace_TrimsName(string name)
    {
        // Arrange
        var expectedName = "Super Couple";

        // Act
        var pair = new Pair(name);

        // Assert
        Assert.Equal(expectedName, pair.Name);
    }
}
