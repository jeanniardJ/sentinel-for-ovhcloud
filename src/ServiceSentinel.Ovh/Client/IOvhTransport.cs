namespace ServiceSentinel.Ovh.Client;

/// <summary>Single raw call to the OVHcloud API. Seam that lets tests replace the SDK.</summary>
public interface IOvhTransport
{
    Task<T> GetAsync<T>(string path, TimeSpan timeout);
}
