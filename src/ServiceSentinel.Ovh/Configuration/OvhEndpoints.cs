namespace ServiceSentinel.Ovh.Configuration;

/// <summary>Endpoint names understood by the official OVHcloud C# SDK.</summary>
public static class OvhEndpoints
{
    public const string Default = "ovh-eu";

    public static readonly IReadOnlySet<string> Known = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "ovh-eu", "ovh-ca", "ovh-us",
        "kimsufi-eu", "kimsufi-ca",
        "soyoustart-eu", "soyoustart-ca",
    };

    public static bool IsValid(string? endpoint) =>
        !string.IsNullOrWhiteSpace(endpoint)
        && (Known.Contains(endpoint)
            || (Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps));
}
