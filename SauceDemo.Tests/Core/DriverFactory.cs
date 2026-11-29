using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using SauceDemo.Tests.Config;

namespace SauceDemo.Tests.Core;

public static class DriverFactory
{
    public static IWebDriver Create(TestConfig config)
    {
        switch (config.Browser.Trim().ToLowerInvariant())
        {
            case "chrome":
                return new ChromeDriver(BuildChromeOptions(config));
            case "firefox":
                return new FirefoxDriver(BuildFirefoxOptions(config));
            case "edge":
                return new EdgeDriver(BuildEdgeOptions(config));
            default:
                throw new ArgumentException(
                    $"Trinh duyet khong duoc ho tro: '{config.Browser}'. Chi ho tro: Chrome, Firefox, Edge.");
        }
    }

    private static ChromeOptions BuildChromeOptions(TestConfig config)
    {
        var options = new ChromeOptions();
        if (config.Headless) options.AddArgument("--headless=new");
        options.AddArguments(
            $"--window-size={config.WindowWidth},{config.WindowHeight}",
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--incognito",
            "--disable-features=PasswordLeakDetection");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
        return options;
    }

    private static FirefoxOptions BuildFirefoxOptions(TestConfig config)
    {
        var options = new FirefoxOptions();
        if (config.Headless) options.AddArgument("--headless");
        options.AddArguments(
            $"--width={config.WindowWidth}",
            $"--height={config.WindowHeight}");
        return options;
    }

    private static EdgeOptions BuildEdgeOptions(TestConfig config)
    {
        var options = new EdgeOptions();
        if (config.Headless) options.AddArgument("--headless=new");
        options.AddArguments(
            $"--window-size={config.WindowWidth},{config.WindowHeight}",
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--inprivate");
        return options;
    }
}
