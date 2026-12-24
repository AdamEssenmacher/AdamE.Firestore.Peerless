namespace AdamE.Firestore.Peerless.Benchmarks;

// Decide before parsing options. Even malformed launches must report through the channel the host polls.
internal readonly record struct AndroidResultPolicy(bool FilePolling)
{
    public static AndroidResultPolicy From(Func<string, bool> hasExtra) =>
        new(hasExtra("memoryStudy") || hasExtra("workload") || hasExtra("stressCycles") || hasExtra("lifecycle"));

    public string ResultsDirectory(string? external, Func<string?> privateDirectory) =>
        external ?? (FilePolling ? null : privateDirectory())
            ?? throw new InvalidOperationException("No results directory accessible to the benchmark launcher.");
}
