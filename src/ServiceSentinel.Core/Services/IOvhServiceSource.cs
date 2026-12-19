namespace ServiceSentinel.Core.Services;

/// <summary>Lists the services of one OVHcloud product family on the configured account.</summary>
public interface IOvhServiceSource
{
    OvhServiceType Type { get; }

    Task<IReadOnlyList<OvhService>> GetServicesAsync(CancellationToken cancellationToken);
}
