namespace ServiceSentinel.Ovh.Client;

/// <summary>Category of an OVHcloud API failure, used by callers to decide how to react.</summary>
public enum OvhApiErrorKind
{
    /// <summary>Network error, timeout or server-side error: worth retrying later.</summary>
    Transient,

    /// <summary>Invalid, expired or insufficient credentials.</summary>
    Authentication,

    /// <summary>The requested resource does not exist on this account.</summary>
    NotFound,

    /// <summary>Any other API error (bad parameters, conflict, unexpected response...).</summary>
    Other,
}

/// <summary>Error raised by <see cref="IOvhApiClient"/> once retries are exhausted.</summary>
public sealed class OvhApiException(OvhApiErrorKind kind, string path, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public OvhApiErrorKind Kind { get; } = kind;

    /// <summary>API path that failed (e.g. <c>/vps</c>). Never contains credentials.</summary>
    public string Path { get; } = path;
}
