namespace ServiceSentinel.Ovh.Client;

/// <summary>Read-only access to the OVHcloud API for the configured account.</summary>
public interface IOvhApiClient
{
    /// <summary>
    /// Calls <c>GET {path}</c> and deserializes the JSON response.
    /// Transient failures are retried; other failures raise <see cref="OvhApiException"/>.
    /// </summary>
    Task<T> GetAsync<T>(string path, CancellationToken cancellationToken = default);
}
