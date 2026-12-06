using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace SuperPass.Domain;

public sealed class Word
{
    public string Text { get; }

    public Word(string text)
    {
        if (text == null)
            throw new ArgumentNullException(nameof(text), "A valid word is required.");

        text = CleanText(text);

        if (!IsValidWord(text))
            throw new ArgumentException("A valid word is required.", nameof(text));

        Text = text;
    }

    public static bool TryCreate(string? text, [NotNullWhen(true)] out Word? word)
    {
        var cleanText = CleanText(text);

        if (!IsValidWord(cleanText))
        {
            word = null;
            return false;
        }

        word = new Word(cleanText, isClean: true);
        return true;
    }

    private Word(string cleanText, bool isClean)
    {
        Text = cleanText;
    }

    private static string CleanText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";

        text = text.Trim();
        text = TrimHyphens(text);
        text = RemoveDuplicateHyphens(text);

        return text;
    }

    private static string TrimHyphens(string text)
    {
        return text.Trim('-');
    }

    private static string RemoveDuplicateHyphens(string text)
    {
        return Regex.Replace(text, "-{2,}", "-");
    }

    private static bool IsValidWord(string cleanText)
    {
        return cleanText.Length > 0 && !HasInvalidCharacters(cleanText);
    }

    private static bool HasInvalidCharacters(string text)
    {
        foreach (var letter in text)
        {
            if (!(IsLatinLetter(letter) || letter == '-'))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsLatinLetter(char letter)
    {
        const char lastLatinCharacter = '\u024F';

        bool hasLetterCase = char.IsUpper(letter) || char.IsLower(letter);

        return hasLetterCase && letter <= lastLatinCharacter;
    }
}
