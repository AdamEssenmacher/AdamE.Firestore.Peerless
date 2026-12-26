using System.Globalization;
using AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// Holds the benchmark apps' statement of the shims' rule for changes-only frames (ChangesBackoff) to the vectors
/// worked out by hand in benchmarks/Shared/ChangesBackoff.vectors.txt. scripts/test-benchmark-scripts.sh holds the
/// scripts' statement of it to the same file.
/// </summary>
internal static class ChangesBackoffVectors
{
    public static int Run(string path)
    {
        int checkedSnapshots = 0;
        string name = "(no case)";
        ChangesBackoff? rule = null;
        string[] lines = File.ReadAllLines(path);
        for (int number = 1; number <= lines.Length; number++)
        {
            string line = lines[number - 1].Trim();
            if (line.Length == 0 || line[0] == '#')
                continue;
            if (line.StartsWith("case ", StringComparison.Ordinal))
            {
                name = line[5..];
                rule = null;
                continue;
            }

            string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words[0] == "options")
            {
                rule = new ChangesBackoff(
                    appMetadata: words[1] switch
                    {
                        "metadata" => true,
                        "plain" => false,
                        _ => throw new InvalidOperationException($"{path}:{number}: options start with plain or metadata."),
                    },
                    always: words.Contains("always"),
                    maxBackoff: words.FirstOrDefault(word => word.StartsWith("max=", StringComparison.Ordinal)) is { } max
                        ? int.Parse(max[4..], CultureInfo.InvariantCulture)
                        : ChangesBackoff.MaxBackoff);
                continue;
            }

            if (rule is null || words.Length != 11 || words[7] != "=")
                throw new InvalidOperationException($"{path}:{number}: not a snapshot of a case with options: {line}");
            var snapshot = new ViewSnapshot(
                Number(words[0]), words[1] == "p", words[2] == "c", Number(words[3]), Number(words[4]), Number(words[5]),
                Number(words[6]));
            string due = rule.Next(snapshot) switch
            {
                FrameDue.ChangesOnly => "changes",
                FrameDue.NotRaised => "not-raised",
                FrameDue.FullNotAsked => "full-backing-off",
                FrameDue.FullTooLong => "full-too-long",
                FrameDue.Full => "full",
                _ => "nothing",
            };
            if (due != words[8] || rule.Quiet != Number(words[9]) || rule.Backoff != Number(words[10]))
            {
                throw new InvalidOperationException(
                    $"{path}:{number} ({name}): {line}: got {due} {rule.Quiet} {rule.Backoff}");
            }

            checkedSnapshots++;
        }

        // A file that lost its cases would pass as well as one that holds.
        if (checkedSnapshots < 300)
            throw new InvalidOperationException($"{path}: only {checkedSnapshots} snapshots to check.");
        return checkedSnapshots;
    }

    private static int Number(string text) => int.Parse(text, NumberStyles.None, CultureInfo.InvariantCulture);
}
