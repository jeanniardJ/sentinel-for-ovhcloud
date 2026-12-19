namespace ServiceSentinel.Core.Services;

/// <summary>Kind of OVHcloud product tracked by Sentinel.</summary>
public enum OvhServiceType
{
    Unknown = 0,
    Vps,
    DedicatedServer,
    Domain,
    WebHosting,
}
