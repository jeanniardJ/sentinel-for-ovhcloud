using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using ServiceSentinel.Ovh.Client;
using ServiceSentinel.Ovh.Configuration;

namespace ServiceSentinel.Ovh;

public static class OvhServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IOvhApiClient"/>, configured from the <c>OVH_*</c> environment variables.
    /// The configuration is validated when the host starts, so missing credentials stop the app early.
    /// </summary>
    public static IServiceCollection AddOvhApiClient(this IServiceCollection services)
    {
        services.AddOptions<OvhOptions>().ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigureOptions<OvhOptions>, OvhOptionsSetup>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<OvhOptions>, OvhOptionsValidator>());

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IOvhTransport>(sp => new OvhSdkTransport(
            sp.GetRequiredService<IOptions<OvhOptions>>(),
            new HttpClient { Timeout = Timeout.InfiniteTimeSpan }));
        services.TryAddSingleton<IOvhApiClient, OvhApiClient>();

        return services;
    }
}
