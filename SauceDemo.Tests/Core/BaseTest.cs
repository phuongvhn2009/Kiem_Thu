using System.Diagnostics;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using SauceDemo.Tests.Config;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.Utilities;

namespace SauceDemo.Tests.Core;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestConfig Config = null!;
    protected LoginPage LoginPage = null!;
    private Stopwatch stopwatch = null!;

    [SetUp]
    public void SetUp()
    {
        stopwatch = Stopwatch.StartNew();
        Config = ConfigReader.Load();
        Log.Info($"START {TestContext.CurrentContext.Test.Name} | Browser={Config.Browser} | BaseUrl={Config.BaseUrl}");

        Driver = DriverFactory.Create(Config);
        LoginPage = new LoginPage(Driver, Config.TimeoutSeconds);
        try
        {
            LoginPage.MoTrang(Config.BaseUrl);
        }
        catch
        {
            try { Driver.Quit(); } finally { Driver.Dispose(); Driver = null!; }
            throw;
        }
    }

    [TearDown]
    public void TearDown()
    {
        stopwatch?.Stop();
        var durationMs = stopwatch?.ElapsedMilliseconds ?? 0;
        var testName = TestContext.CurrentContext.Test.Name;
        var currentUrl = Config?.BaseUrl ?? "";

        try
        {
            if (Driver is not null && !string.IsNullOrWhiteSpace(Driver.Url))
                currentUrl = Driver.Url;
        }
        catch { }

        try
        {
            var result = TestContext.CurrentContext.Result;
            if (result.Outcome.Status == TestStatus.Failed)
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
                var screenshotPath = ScreenshotHelper.Capture(Driver, dir) ?? "";
                var error = CompactSingleLine(result.Message);
                Log.Error($"FAIL {testName} ({durationMs}ms) | URL={currentUrl} | Error={error} | Screenshot={screenshotPath}");
            }
            else
            {
                Log.Info($"PASS {testName} ({durationMs}ms) | URL={currentUrl}");
            }
        }
        finally
        {
            try { Driver?.Quit(); } finally { Driver?.Dispose(); }
        }
    }

    private static string CompactSingleLine(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? ""
            : string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
