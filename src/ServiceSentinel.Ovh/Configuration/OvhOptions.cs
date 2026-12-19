namespace ServiceSentinel.Ovh.Configuration;

/// <summary>
/// OVHcloud API credentials and client settings, read from environment variables
/// (see <see cref="OvhEnvironmentVariables"/>).
/// </summary>
public sealed class OvhOptions
{
    /// <summary>Endpoint name (<c>ovh-eu</c>, <c>ovh-ca</c>, <c>ovh-us</c>, ...) or full https URL.</summary>
    public string Endpoint { get; set; } = OvhEndpoints.Default;

    public string ApplicationKey { get; set; } = string.Empty;

    public string ApplicationSecret { get; set; } = string.Empty;

    public string ConsumerKey { get; set; } = string.Empty;

    /// <summary>Timeout of a single API call.</summary>
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Number of retries after a transient failure (network error, timeout, 5xx).</summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>Base delay of the exponential backoff between retries.</summary>
    public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>Never exposes secrets, so the options can be logged safely.</summary>
    public override string ToString() =>
        $"OvhOptions {{ Endpoint = {Endpoint}, ApplicationKey = {Mask(ApplicationKey)}, " +
        $"ApplicationSecret = ***, ConsumerKey = ***, RequestTimeout = {RequestTimeout}, MaxRetries = {MaxRetries} }}";

    private static string Mask(string value) =>
        value.Length <= 4 ? "***" : string.Concat(value.AsSpan(0, 4), "***");
}
