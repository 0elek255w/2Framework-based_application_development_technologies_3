using Microsoft.Extensions.Configuration;
using Pr3.ConfigAndSecurity.Config;
using Xunit;

namespace Pr3.ConfigAndSecurity.Tests;

public sealed class ConfigurationPriorityTests
{
    [Fact]
    public void Source_Priority_Works_As_Stated()
    {
        var file = new Dictionary<string, string?>
        {
            ["App:RateLimits:ReadPerMinute"] = "10"
        };

        var env = new Dictionary<string, string?>
        {
            ["App:RateLimits:ReadPerMinute"] = "20"
        };

        var args = new Dictionary<string, string?>
        {
            ["App:RateLimits:ReadPerMinute"] = "30"
        };

        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(file)
            .AddInMemoryCollection(env)
            .AddInMemoryCollection(args)
            .Build();

        var opt = new AppOptions();
        cfg.GetSection("App").Bind(opt);

        Assert.Equal(30, opt.RateLimits.ReadPerMinute);
    }

    [Fact]
    public void Incorrect_Settings_Gives_Validation_Errors()
    {
        var opt = new AppOptions
        {
            TrustedOrigins = Array.Empty<string>(),
            RateLimits = new RateLimitOptions { ReadPerMinute = 0, WritePerMinute = 0 }
        };

        var errors = AppOptionsValidator.Validate(opt);

        Assert.True(errors.Count >= 2);
        Assert.Contains(errors, e => e.Contains("доверенных", StringComparison.OrdinalIgnoreCase));
    }
}
