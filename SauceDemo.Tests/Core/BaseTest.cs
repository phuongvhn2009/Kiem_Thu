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

    [SetUp]
    public void SetUp()
    {
        Config = ConfigReader.Load();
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
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
                ScreenshotHelper.Capture(Driver, dir);
            }
        }
        finally
        {
            try { Driver?.Quit(); } finally { Driver?.Dispose(); }
        }
    }
}
