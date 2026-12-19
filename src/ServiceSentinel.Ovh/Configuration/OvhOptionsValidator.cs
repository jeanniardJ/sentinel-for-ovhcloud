using Microsoft.Extensions.Options;

namespace ServiceSentinel.Ovh.Configuration;

/// <summary>
/// Validates <see cref="OvhOptions"/> at startup. Error messages name the environment
/// variable to fix and never include the configured values.
/// </summary>
public sealed class OvhOptionsValidator : IValidateOptions<OvhOptions>
{
    public ValidateOptionsResult Validate(string? name, OvhOptions options)
    {
        var errors = new List<string>();

        if (!OvhEndpoints.IsValid(options.Endpoint))
        {
            errors.Add($"{OvhEnvironmentVariables.Endpoint} must be one of {string.Join(", ", OvhEndpoints.Known)} or an https URL.");
        }

        RequireCredential(errors, options.ApplicationKey, OvhEnvironmentVariables.ApplicationKey);
        RequireCredential(errors, options.ApplicationSecret, OvhEnvironmentVariables.ApplicationSecret);
        RequireCredential(errors, options.ConsumerKey, OvhEnvironmentVariables.ConsumerKey);

        if (options.RequestTimeout <= TimeSpan.Zero || options.RequestTimeout > TimeSpan.FromMinutes(5))
        {
            errors.Add($"{OvhEnvironmentVariables.RequestTimeoutSeconds} must be a whole number of seconds between 1 and 300.");
        }

        if (options.MaxRetries is < 0 or > 10)
        {
            errors.Add($"{OvhEnvironmentVariables.MaxRetries} must be a whole number between 0 and 10.");
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }

    private static void RequireCredential(List<string> errors, string value, string variable)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"{variable} is required. Create API credentials at https://eu.api.ovh.com/createToken/ (or your region's equivalent).");
        }
        else if (value.Any(char.IsWhiteSpace))
        {
            errors.Add($"{variable} must not contain spaces.");
        }
    }
}
