using System.Diagnostics.CodeAnalysis;

namespace SuperPass.Domain;

public sealed class Word
{
    public string Text { get; }

    public Word(string text)
    {
        if (text == null)
            throw new ArgumentNullException(nameof(text), "A valid word is required");

        if (IsMissingText(text))
            throw new ArgumentException("A valid word is required.", nameof(text));

        Text = text.Trim();
    }

    public static bool TryCreate(string? text, [NotNullWhen(true)] out Word? word)
    {
        if (IsMissingText(text))
        {
            word = null;
            return false;
        }

        word = new Word(text);
        return true;
    }

    private static bool IsMissingText([NotNullWhen(false)] string? text)
    {
        return string.IsNullOrWhiteSpace(text);
    }
}