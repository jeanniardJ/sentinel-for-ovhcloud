using ServiceSentinel.Ovh.Client;

namespace ServiceSentinel.Worker;

/// <summary>
/// Verifies at startup that the OVHcloud API is reachable with the configured credentials.
/// A failure is logged but does not stop the worker.
/// </summary>
internal sealed partial class OvhConnectivityCheck(IOvhApiClient ovh, ILogger<OvhConnectivityCheck> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var me = await ovh.GetAsync<MeResponse>("/me", stoppingToken);
            LogConnected(logger, me.Nichandle ?? "unknown");
        }
        catch (OvhApiException ex)
        {
            LogFailed(logger, ex.Kind, ex.Message);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Connected to the OVHcloud API as {Nichandle}")]
    private static partial void LogConnected(ILogger logger, string nichandle);

    [LoggerMessage(Level = LogLevel.Error, Message = "Cannot reach the OVHcloud API ({Kind}): {Reason}")]
    private static partial void LogFailed(ILogger logger, OvhApiErrorKind kind, string reason);

    private sealed record MeResponse(string? Nichandle);
}
