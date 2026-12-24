using System.Net;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class InitialWriteTests
{
    [Fact]
    public async Task Retries_transport_failure_until_local_network_is_available()
    {
        int attempts = 0;
        await InitialWrite.RunAsync(_ => ++attempts == 1
            ? Task.FromException(new HttpRequestException("Local Network prompt"))
            : Task.CompletedTask, TestContext.Current.CancellationToken);
        Assert.Equal(2, attempts);
    }

    [Fact]
    public async Task Http_status_errors_are_never_retried()
    {
        int attempts = 0;
        var failure = new HttpRequestException("Denied", null, HttpStatusCode.Forbidden);
        var error = await Assert.ThrowsAsync<HttpRequestException>(() =>
            InitialWrite.RunAsync(_ => ++attempts == 1 ? Task.FromException(failure) : Task.CompletedTask,
                TestContext.Current.CancellationToken));
        Assert.Same(failure, error);
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task Cancellation_ends_transport_retries()
    {
        int attempts = 0;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => InitialWrite.RunAsync(token =>
        {
            Assert.Equal(timeout.Token, token);
            attempts++;
            timeout.Cancel();
            return Task.FromException(new HttpRequestException("Unavailable"));
        }, timeout.Token));
        Assert.Equal(1, attempts);
    }
}
