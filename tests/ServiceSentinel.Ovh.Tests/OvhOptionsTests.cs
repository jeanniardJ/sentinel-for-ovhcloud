using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ServiceSentinel.Ovh.Configuration;

namespace ServiceSentinel.Ovh.Tests;

public class OvhOptionsTests
{
    private static readonly Dictionary<string, string?> ValidEnvironment = new()
    {
        ["OVH_ENDPOINT"] = "ovh-eu",
        ["OVH_APPLICATION_KEY"] = "appkey123456",
        ["OVH_APPLICATION_SECRET"] = "super-secret-value",
        ["OVH_CONSUMER_KEY"] = "consumer-secret-value",
    };

    private static IOptions<OvhOptions> Build(Dictionary<string, string?> environment)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(environment).Build();
        return new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddOvhApiClient()
            .BuildServiceProvider()
            .GetRequiredService<IOptions<OvhOptions>>();
    }

    [Fact]
    public void Reads_credentials_from_environment_variables()
    {
        var options = Build(ValidEnvironment).Value;

        Assert.Equal("ovh-eu", options.Endpoint);
        Assert.Equal("appkey123456", options.ApplicationKey);
        Assert.Equal("super-secret-value", options.ApplicationSecret);
        Assert.Equal("consumer-secret-value", options.ConsumerKey);
    }

    [Fact]
    public void Reads_optional_timeout_and_retries()
    {
        var options = Build(new(ValidEnvironment)
        {
            ["OVH_REQUEST_TIMEOUT_SECONDS"] = "10",
            ["OVH_MAX_RETRIES"] = "5",
        }).Value;

        Assert.Equal(TimeSpan.FromSeconds(10), options.RequestTimeout);
        Assert.Equal(5, options.MaxRetries);
    }

    [Fact]
    public void Missing_credentials_produce_one_clear_error_per_variable()
    {
        var ex = Assert.Throws<OptionsValidationException>(() => Build(new()).Value);

        Assert.Contains(ex.Failures, f => f.StartsWith("OVH_APPLICATION_KEY is required"));
        Assert.Contains(ex.Failures, f => f.StartsWith("OVH_APPLICATION_SECRET is required"));
        Assert.Contains(ex.Failures, f => f.StartsWith("OVH_CONSUMER_KEY is required"));
    }

    [Theory]
    [InlineData("OVH_ENDPOINT", "ovh-mars")]
    [InlineData("OVH_ENDPOINT", "http://insecure.example.com/1.0")]
    [InlineData("OVH_REQUEST_TIMEOUT_SECONDS", "abc")]
    [InlineData("OVH_REQUEST_TIMEOUT_SECONDS", "0")]
    [InlineData("OVH_MAX_RETRIES", "-1")]
    [InlineData("OVH_MAX_RETRIES", "many")]
    [InlineData("OVH_CONSUMER_KEY", "with space")]
    public void Invalid_values_are_rejected_and_name_the_variable(string variable, string value)
    {
        var ex = Assert.Throws<OptionsValidationException>(() => Build(new(ValidEnvironment) { [variable] = value }).Value);

        Assert.Contains(ex.Failures, f => f.StartsWith(variable));
    }

    [Fact]
    public void Accepts_known_endpoints_and_https_urls()
    {
        Assert.True(OvhEndpoints.IsValid("ovh-ca"));
        Assert.True(OvhEndpoints.IsValid("OVH-US"));
        Assert.True(OvhEndpoints.IsValid("https://eu.api.ovh.com/1.0"));
    }

    [Fact]
    public void Validation_errors_never_contain_secret_values()
    {
        var ex = Assert.Throws<OptionsValidationException>(() => Build(new(ValidEnvironment)
        {
            ["OVH_ENDPOINT"] = "bogus",
            ["OVH_CONSUMER_KEY"] = "leaky secret",
        }).Value);

        Assert.DoesNotContain("super-secret-value", ex.Message);
        Assert.DoesNotContain("leaky secret", ex.Message);
    }

    [Fact]
    public void ToString_masks_secrets()
    {
        var text = Build(ValidEnvironment).Value.ToString();

        Assert.DoesNotContain("super-secret-value", text);
        Assert.DoesNotContain("consumer-secret-value", text);
        Assert.DoesNotContain("appkey123456", text);
        Assert.Contains("ovh-eu", text);
    }
}
