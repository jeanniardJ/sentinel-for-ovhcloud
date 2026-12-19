using ServiceSentinel.Ovh;
using ServiceSentinel.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOvhApiClient();
builder.Services.AddHostedService<OvhConnectivityCheck>();

var host = builder.Build();

try
{
    await host.RunAsync();
}
catch (Microsoft.Extensions.Options.OptionsValidationException ex)
{
    // Configuration errors are reported without a stack trace and never include secret values.
    Console.Error.WriteLine("Sentinel for OVHcloud cannot start, the configuration is invalid:");
    foreach (var failure in ex.Failures)
    {
        Console.Error.WriteLine($"  - {failure}");
    }

    return 1;
}

return 0;
