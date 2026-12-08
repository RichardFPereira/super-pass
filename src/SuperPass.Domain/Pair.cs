namespace SuperPass.Domain;

public sealed class Pair
{
    public string Name { get; }

    public Pair(string name)
    {
        if (name == null)
            throw new ArgumentNullException(nameof(name), "A valid name is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A valid name is required.", nameof(name));

        Name = name.Trim();
    }
}
