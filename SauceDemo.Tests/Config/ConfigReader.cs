using Microsoft.Extensions.Configuration;

namespace SauceDemo.Tests.Config;

public static class ConfigReader
{
    public static TestConfig Load()
    {
        var root = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("Config/appsettings.json", optional: false)
            .Build();

        var config = root.Get<TestConfig>()
            ?? throw new InvalidDataException("Khong doc duoc cau hinh tu Config/appsettings.json.");

        foreach (var url in new[] { config.BaseUrl, config.LabBaseUrl })
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                throw new InvalidDataException($"URL cau hinh khong hop le: '{url}'.");
        }

        if (string.IsNullOrWhiteSpace(config.Browser) ||
            config.TimeoutSeconds <= 0 ||
            config.WindowWidth <= 0 ||
            config.WindowHeight <= 0)
        {
            throw new InvalidDataException("Browser, TimeoutSeconds, WindowWidth va WindowHeight phai hop le.");
        }

        return config;
    }
}
