using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Ovh.Api.Exceptions;
using ServiceSentinel.Ovh.Client;
using ServiceSentinel.Ovh.Configuration;

namespace ServiceSentinel.Ovh.Tests;

public class OvhApiClientTests
{
    private sealed class FakeTransport(params Func<object>[] responses) : IOvhTransport
    {
        public int Calls { get; private set; }

        public Task<T> GetAsync<T>(string path, TimeSpan timeout)
        {
            var next = responses[Math.Min(Calls, responses.Length - 1)];
            Calls++;
            return next() switch
            {
                Exception ex => Task.FromException<T>(ex),
                Task<T> pending => pending,
                var value => Task.FromResult((T)value),
            };
        }
    }

    private static OvhApiClient CreateClient(IOvhTransport transport, int maxRetries = 2, TimeSpan? timeout = null) =>
        new(transport,
            Options.Create(new OvhOptions
            {
                MaxRetries = maxRetries,
                RetryBaseDelay = TimeSpan.FromMilliseconds(1),
                RequestTimeout = timeout ?? TimeSpan.FromSeconds(5),
            }),
            NullLogger<OvhApiClient>.Instance,
            TimeProvider.System);

    [Fact]
    public async Task Returns_the_response_on_success()
    {
        var transport = new FakeTransport(() => "ok");

        var result = await CreateClient(transport).GetAsync<string>("/me");

        Assert.Equal("ok", result);
        Assert.Equal(1, transport.Calls);
    }

    [Fact]
    public async Task Retries_transient_failures_then_succeeds()
    {
        var transport = new FakeTransport(
            () => new NetworkException("boom"),
            () => new HttpException("503"),
            () => "ok");

        var result = await CreateClient(transport, maxRetries: 2).GetAsync<string>("/vps");

        Assert.Equal("ok", result);
        Assert.Equal(3, transport.Calls);
    }

    [Fact]
    public async Task Gives_up_after_max_retries_with_a_transient_error()
    {
        var transport = new FakeTransport(() => new NetworkException("boom"));

        var ex = await Assert.ThrowsAsync<OvhApiException>(() => CreateClient(transport, maxRetries: 2).GetAsync<string>("/vps"));

        Assert.Equal(OvhApiErrorKind.Transient, ex.Kind);
        Assert.Equal("/vps", ex.Path);
        Assert.Equal(3, transport.Calls);
    }

    [Fact]
    public async Task Does_not_retry_authentication_errors()
    {
        var transport = new FakeTransport(() => new InvalidCredentialException("bad"));

        var ex = await Assert.ThrowsAsync<OvhApiException>(() => CreateClient(transport).GetAsync<string>("/me"));

        Assert.Equal(OvhApiErrorKind.Authentication, ex.Kind);
        Assert.Equal(1, transport.Calls);
    }

    [Fact]
    public async Task Maps_not_found()
    {
        var transport = new FakeTransport(() => new ResourceNotFoundException("missing"));

        var ex = await Assert.ThrowsAsync<OvhApiException>(() => CreateClient(transport).GetAsync<string>("/vps/x"));

        Assert.Equal(OvhApiErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task Times_out_a_hanging_call_and_reports_it_as_transient()
    {
        var transport = new FakeTransport(() => new TaskCompletionSource<string>().Task);

        var ex = await Assert.ThrowsAsync<OvhApiException>(() =>
            CreateClient(transport, maxRetries: 0, timeout: TimeSpan.FromMilliseconds(50)).GetAsync<string>("/me"));

        Assert.Equal(OvhApiErrorKind.Transient, ex.Kind);
    }

    [Fact]
    public async Task Caller_cancellation_is_not_swallowed()
    {
        var transport = new FakeTransport(() => new TaskCompletionSource<string>().Task);
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => CreateClient(transport).GetAsync<string>("/me", cts.Token));
    }
}
