namespace ServiceSentinel.Core.Services;

/// <summary>An OVHcloud service discovered on the configured account.</summary>
public sealed class OvhService
{
    /// <summary>OVHcloud service name (e.g. <c>vps-1234abcd.vps.ovh.net</c>), unique per type.</summary>
    public required string ServiceName { get; init; }

    public required OvhServiceType Type { get; init; }

    public string? DisplayName { get; set; }

    /// <summary>State reported by the OVHcloud API (e.g. <c>running</c>, <c>ok</c>).</summary>
    public string? State { get; set; }

    public string? IpAddress { get; set; }

    /// <summary>Expiration date of the service subscription, when known.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    public DateTimeOffset? LastSynchronizedAt { get; set; }
}
