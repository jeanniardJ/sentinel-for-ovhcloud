using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace ServiceSentinel.Ovh.Configuration;

/// <summary>Fills <see cref="OvhOptions"/> from the <c>OVH_*</c> environment variables.</summary>
internal sealed class OvhOptionsSetup(IConfiguration configuration) : IConfigureOptions<OvhOptions>
{
    public void Configure(OvhOptions options)
    {
        options.Endpoint = Read(OvhEnvironmentVariables.Endpoint) ?? options.Endpoint;
        options.ApplicationKey = Read(OvhEnvironmentVariables.ApplicationKey) ?? options.ApplicationKey;
        options.ApplicationSecret = Read(OvhEnvironmentVariables.ApplicationSecret) ?? options.ApplicationSecret;
        options.ConsumerKey = Read(OvhEnvironmentVariables.ConsumerKey) ?? options.ConsumerKey;

        if (Read(OvhEnvironmentVariables.RequestTimeoutSeconds) is { } timeout)
        {
            options.RequestTimeout = int.TryParse(timeout, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
                ? TimeSpan.FromSeconds(seconds)
                : TimeSpan.Zero; // rejected by the validator with a clear message
        }

        if (Read(OvhEnvironmentVariables.MaxRetries) is { } retries)
        {
            options.MaxRetries = int.TryParse(retries, NumberStyles.Integer, CultureInfo.InvariantCulture, out var count)
                ? count
                : -1; // rejected by the validator with a clear message
        }
    }

    private string? Read(string name)
    {
        var value = configuration[name];
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
