using Microsoft.Extensions.Options;
using ServiceSentinel.Ovh.Configuration;

namespace ServiceSentinel.Ovh.Client;

/// <summary><see cref="IOvhTransport"/> backed by the official <c>csharp-ovh</c> SDK.</summary>
internal sealed class OvhSdkTransport : IOvhTransport
{
    private readonly global::Ovh.Api.Client _client;

    public OvhSdkTransport(IOptions<OvhOptions> options, HttpClient httpClient)
    {
        var o = options.Value;
        _client = new global::Ovh.Api.Client(
            o.Endpoint,
            o.ApplicationKey,
            o.ApplicationSecret,
            o.ConsumerKey,
            defaultTimeout: o.RequestTimeout,
            httpClient: httpClient);
    }

    public Task<T> GetAsync<T>(string path, TimeSpan timeout) =>
        _client.GetAsync<T>(path, timeout: timeout);
}
