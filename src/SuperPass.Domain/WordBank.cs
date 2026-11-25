using System.Collections.Immutable;

namespace SuperPass.Domain;

public sealed class WordBank
{
    public IReadOnlyCollection<Word> Words { get; }

    public WordBank(IEnumerable<string?> texts)
    {
        if (texts == null)
            throw new ArgumentNullException(nameof(texts), "A valid list is required.");

        var words = new List<Word>();

        foreach (var text in texts)
        {
            if (Word.TryCreate(text, out Word? word))
            {
                if (!words.Any(w => w.Text.Equals(word.Text, StringComparison.OrdinalIgnoreCase)))
                    words.Add(word);
            }
        }

        Words = words.ToImmutableHashSet();
    }
}
