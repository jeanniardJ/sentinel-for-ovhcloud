namespace ServiceSentinel.Ovh.Configuration;

/// <summary>Names of the environment variables used to configure the OVHcloud API client.</summary>
public static class OvhEnvironmentVariables
{
    public const string Endpoint = "OVH_ENDPOINT";
    public const string ApplicationKey = "OVH_APPLICATION_KEY";
    public const string ApplicationSecret = "OVH_APPLICATION_SECRET";
    public const string ConsumerKey = "OVH_CONSUMER_KEY";
    public const string RequestTimeoutSeconds = "OVH_REQUEST_TIMEOUT_SECONDS";
    public const string MaxRetries = "OVH_MAX_RETRIES";
}
