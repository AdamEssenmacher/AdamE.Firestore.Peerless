namespace AdamE.Firestore.Peerless.Benchmarks;

internal static class RunFailure
{
    // Each note is flushed separately. The launcher can start pulling files as soon as it sees the outcome.
    public static void Publish(Exception error, Action<string, string> note)
    {
        note("failure", error.ToString().ReplaceLineEndings(" | "));
        note("outcome", "failed");
    }
}
