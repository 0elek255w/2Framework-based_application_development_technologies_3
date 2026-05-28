namespace Pr3.ConfigAndSecurity.Config;

public static class AppOptionsValidator
{
    public static IReadOnlyList<string> Validate(AppOptions options)
    {
        var errors = new List<string>();

        if (options.TrustedOrigins.Length == 0)
            errors.Add("The trusted sources list is empty, the service cannot be opened without restrictions");

        foreach (var origin in options.TrustedOrigins)
        {
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
            {
                errors.Add($"The trusted source is specified incorrectly, the value {origin}");
                continue;
            }

            if (uri.Scheme is not ("http" or "https"))
                errors.Add($"The trusted source must have a scheme of http or https, value {origin}");
        }

        if (options.RateLimits.ReadPerMinute <= 0)
            errors.Add("The read limit must be greater than zero");

        if (options.RateLimits.WritePerMinute <= 0)
            errors.Add("The recording limit must be greater than zero");

        if (options.RateLimits.WritePerMinute > options.RateLimits.ReadPerMinute)
            errors.Add("The write limit should not be higher than the read limit, otherwise the protection will appear random");

        return errors;
    }
}
