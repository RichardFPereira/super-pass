namespace SuperPass.Domain;

public sealed class Match
{
    public Pair PairA { get; }
    public Pair PairB { get; }

    public Match(Pair pairA, Pair pairB)
    {
        if (pairA == null)
            throw new ArgumentNullException(nameof(pairA), "Both pairs are required.");

        if (pairB == null)
            throw new ArgumentNullException(nameof(pairB), "Both pairs are required.");

        if (pairA.Name.Equals(pairB.Name, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Both pairs can't have the same name.", nameof(pairB));

        PairA = pairA;
        PairB = pairB;
    }
}
