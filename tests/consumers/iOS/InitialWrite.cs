// Each signed installation gets its own Local Network prompt. Retrying this fixed
// seed before attaching listeners is safe even if an earlier PATCH reached the server.
internal static class InitialWrite
{
    public static async Task RunAsync(Func<CancellationToken, Task> write, CancellationToken token)
    {
        while (true)
        {
            token.ThrowIfCancellationRequested();
            try
            {
                await write(token);
                return;
            }
            catch (HttpRequestException error) when (error.StatusCode is null)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(500), token);
            }
        }
    }
}
