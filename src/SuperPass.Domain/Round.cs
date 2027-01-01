namespace SuperPass.Domain;

public sealed class Round
{
    public const int WordsPerRound = 5;
    private readonly Queue<Word> _queue;
    public string? CurrentWord => _queue.TryPeek(out var result) ? result.Text : null;
    public int Points => WordsPerRound - _queue.Count;
    public bool HasEnded => _queue.Count == 0;

    public Round(IEnumerable<Word> words)
    {
        if (words == null)
            throw new ArgumentNullException(nameof(words), "Round list can't be null");

        words = words.ToList();

        if (words.Any(w => w == null))
            throw new ArgumentException("Round list can't have null word.", nameof(words));

        if (words.Count() != WordsPerRound)
            throw new ArgumentException("Round list must have five words to start.", nameof(words));

        if (words.DistinctBy(w => w.Text, StringComparer.OrdinalIgnoreCase).Count() != words.Count())
            throw new ArgumentException("Round list can't have same words more than once.", nameof(words));

        _queue = new Queue<Word>(words);
    }

    public void Hit()
    {
        if (HasEnded)
            throw new InvalidOperationException("The round has already ended. No more words to hit.");

        _queue.Dequeue();
    }

    public void Skip()
    {
        if (HasEnded)
            throw new InvalidOperationException("The round has already ended. No more words to skip.");

        _queue.Enqueue(_queue.Dequeue());
    }
}

