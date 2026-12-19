using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Ovh.Api.Exceptions;
using ServiceSentinel.Ovh.Configuration;

namespace ServiceSentinel.Ovh.Client;

/// <summary>
/// <see cref="IOvhApiClient"/> that adds a per-call timeout, retries with exponential backoff
/// on transient failures, and maps SDK exceptions to <see cref="OvhApiException"/>.
/// </summary>
public sealed class OvhApiClient(
    IOvhTransport transport,
    IOptions<OvhOptions> options,
    ILogger<OvhApiClient> logger,
    TimeProvider timeProvider) : IOvhApiClient
{
    private readonly OvhOptions _options = options.Value;

    public async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        for (var attempt = 0; ; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return await transport.GetAsync<T>(path, _options.RequestTimeout)
                    .WaitAsync(_options.RequestTimeout, timeProvider, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                var error = Map(path, ex);
                if (error.Kind != OvhApiErrorKind.Transient || attempt >= _options.MaxRetries)
                {
                    logger.LogWarning(ex, "OVHcloud API call GET {Path} failed ({Kind}) after {Attempts} attempt(s)", path, error.Kind, attempt + 1);
                    throw error;
                }

                var delay = _options.RetryBaseDelay * Math.Pow(2, attempt);
                logger.LogInformation("OVHcloud API call GET {Path} failed transiently, retry {Retry}/{MaxRetries} in {Delay}", path, attempt + 1, _options.MaxRetries, delay);
                await Task.Delay(delay, timeProvider, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    internal static OvhApiException Map(string path, Exception ex) => ex switch
    {
        OvhApiException already => already,
        TimeoutException or TaskCanceledException => new(OvhApiErrorKind.Transient, path, $"OVHcloud API call GET {path} timed out.", ex),
        NetworkException or HttpRequestException => new(OvhApiErrorKind.Transient, path, $"Network error calling OVHcloud API GET {path}.", ex),
        HttpException => new(OvhApiErrorKind.Transient, path, $"OVHcloud API returned a server error for GET {path}.", ex),
        InvalidKeyException or InvalidCredentialException or NotCredentialException
            or NotGrantedCallException or ForbiddenException => new(OvhApiErrorKind.Authentication, path,
                $"OVHcloud API rejected the credentials for GET {path}. Check the OVH_* variables and the rights granted to the consumer key.", ex),
        ResourceNotFoundException => new(OvhApiErrorKind.NotFound, path, $"OVHcloud resource GET {path} was not found.", ex),
        _ => new(OvhApiErrorKind.Other, path, $"OVHcloud API call GET {path} failed: {ex.GetType().Name}.", ex),
    };
}
