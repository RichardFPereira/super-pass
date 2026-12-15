namespace SuperPass.Domain;

public sealed class Match
{
    private const int MinimumWords = 40;

    public Pair PairA { get; }
    public Pair PairB { get; }

    public Match(Pair pairA, Pair pairB, WordBank wordBank)
    {
        if (pairA == null)
            throw new ArgumentNullException(nameof(pairA), "Both pairs are required.");

        if (pairB == null)
            throw new ArgumentNullException(nameof(pairB), "Both pairs are required.");

        if (wordBank == null)
            throw new ArgumentNullException(nameof(wordBank), "Word bank is required to start a match.");

        if (pairA.Name.Equals(pairB.Name, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Both pairs can't have the same name.", nameof(pairB));

        if (wordBank.Words.Count < MinimumWords)
            throw new ArgumentException($"Word bank should have at least {MinimumWords} words to start a match.", nameof(wordBank));

        PairA = pairA;
        PairB = pairB;
    }
}
