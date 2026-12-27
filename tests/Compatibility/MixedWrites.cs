namespace AdamE.Firestore.Peerless.Tests.Compatibility;

/// <summary>What one step of a <see cref="MixedWrites"/> run does.</summary>
internal enum MixedKind
{
    /// <summary>The step's writes are committed from outside the SDK, in one commit.</summary>
    Outside,

    /// <summary>The step's writes go through the SDK on the device: one alone, several as one batch.</summary>
    Local,

    /// <summary>
    /// One write through the SDK that sets a document to the rank it already has: to Firestore only the document's
    /// pending state changes, which a listener without metadata changes is never told.
    /// </summary>
    LocalEqual,

    /// <summary>The device's network is disabled. Every step until <see cref="Online"/> is the device's own.</summary>
    Offline,

    /// <summary>The device's network is enabled again.</summary>
    Online,
}

/// <summary>One step. A write with no rank deletes its document; any other leaves it with that rank alone.</summary>
internal sealed record MixedStep(MixedKind Kind, IReadOnlyList<(string Id, int? Rank)> Writes)
{
    public override string ToString() =>
        Writes.Count == 0 ? $"{Kind}" : $"{Kind} {string.Join(", ", Writes.Select(write => $"{write.Id}={write.Rank?.ToString() ?? "deleted"}"))}";
}

/// <summary>
/// A seeded plan of writes to one collection whose documents each hold an integer <c>rank</c>, some made on the
/// device and some from outside it, with the network going off and on: the same steps for a seed on every platform
/// and in every run. It only plans. The Android and iOS hosts each have a case, <c>changes-mixed-writes</c>, that
/// carries each step out against Firestore and compares what its listeners are shown, with the same seed and sizes
/// unless told otherwise. Ranks are never shared by two documents, so a query ordered by rank has one order.
/// </summary>
/// <remarks>
/// The iOS host's other random case, <c>changes-random</c>, has a generator of its own, so there a seed means
/// different steps.
/// </remarks>
internal sealed class MixedWrites
{
    private const int FewestDocuments = 6;
    private const int MostOfflineSteps = 4;

    private readonly Random random;
    private readonly string[] ids;
    private readonly Dictionary<string, int> ranks = new(StringComparer.Ordinal);
    private int offlineSteps;

    /// <summary>
    /// <paramref name="existing"/> of the <paramref name="documents"/> ids exist before the first step, with the
    /// ranks of <see cref="Documents"/>; the rest are there for steps to create.
    /// </summary>
    public MixedWrites(int seed, int documents, int existing)
    {
        random = new Random(seed);
        ids = [.. Enumerable.Range(0, documents).Select(index => $"m{index:00}")];
        foreach (string id in ids.Take(existing))
            ranks[id] = NewRank();
    }

    /// <summary>Whether the device's network is on after the steps planned so far.</summary>
    public bool Online { get; private set; } = true;

    /// <summary>
    /// The documents that exist once every step planned so far has reached the server, lowest rank first: before the
    /// first step, what the test seeds.
    /// </summary>
    public (string Id, int Rank)[] Documents => [.. ranks.Select(pair => (pair.Key, pair.Value)).OrderBy(document => document.Value)];

    /// <summary>Plans the next step, as if the one before it has been carried out.</summary>
    public MixedStep Next()
    {
        int roll = random.Next(100);
        if (!Online)
        {
            if (++offlineSteps > MostOfflineSteps || roll < 20)
                return Connect();
            return roll < 60 ? new(MixedKind.Local, [Write()])
                : roll < 80 ? new(MixedKind.Local, Several())
                : Equal();
        }

        if (roll < 25)
            return new(MixedKind.Outside, [Write()]);
        if (roll < 35)
            return new(MixedKind.Outside, Several());
        if (roll < 60)
            return new(MixedKind.Local, [Write()]);
        if (roll < 72)
            return new(MixedKind.Local, Several());
        if (roll < 87)
            return Equal();
        Online = false;
        offlineSteps = 0;
        return new(MixedKind.Offline, []);
    }

    /// <summary>The step that ends a run with the network on, or null when it already is.</summary>
    public MixedStep? Finish() => Online ? null : Connect();

    private MixedStep Connect()
    {
        Online = true;
        return new(MixedKind.Online, []);
    }

    private MixedStep Equal()
    {
        string id = ranks.Keys.Order(StringComparer.Ordinal).ElementAt(random.Next(ranks.Count));
        return new(MixedKind.LocalEqual, [(id, ranks[id])]);
    }

    private (string Id, int? Rank)[] Several()
    {
        int count = random.Next(2, 6);
        List<string> chosen = [];
        while (chosen.Count < count)
        {
            string id = ids[random.Next(ids.Length)];
            if (!chosen.Contains(id))
                chosen.Add(id);
        }

        return [.. chosen.Select(Write)];
    }

    private (string Id, int? Rank) Write() => Write(ids[random.Next(ids.Length)]);

    // A document that exists is deleted three times in ten, while enough are left; otherwise it gets a new rank,
    // which creates one that doesn't exist.
    private (string Id, int? Rank) Write(string id)
    {
        if (ranks.ContainsKey(id) && ranks.Count > FewestDocuments && random.Next(10) < 3)
        {
            ranks.Remove(id);
            return (id, null);
        }

        int rank = NewRank();
        ranks[id] = rank;
        return (id, rank);
    }

    private int NewRank()
    {
        while (true)
        {
            int rank = random.Next(1, 10_000);
            if (!ranks.ContainsValue(rank))
                return rank;
        }
    }
}
