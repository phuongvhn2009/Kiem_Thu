using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class DynamicLoadingTests
{
    private IWebDriver driver = null!;
    private TheInternetPage page = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArguments(
            "--headless=new",
            "--window-size=1440,1000",
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--incognito",
            "--disable-features=PasswordLeakDetection");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        driver = new ChromeDriver(options);
        page = new TheInternetPage(driver);
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed &&
                driver is ITakesScreenshot camera)
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
                Directory.CreateDirectory(dir);
                var invalidChars = Path.GetInvalidFileNameChars();
                var safeName = string.Concat(TestContext.CurrentContext.Test.Name
                    .Select(c => invalidChars.Contains(c) ? '_' : c));
                var filePath = Path.Combine(dir, $"{safeName}.png");
                camera.GetScreenshot().SaveAsFile(filePath);
                TestContext.AddTestAttachment(filePath);
            }
        }
        finally
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }

    [Test, Explicit("Co y khong cho de chung minh loi NoSuchElementException (Lab 3 Phan A)")]
    public void DynamicLoading_KhongCho_BiLoiNoSuchElementException()
    {
        page.MoTrang("https://the-internet.herokuapp.com/dynamic_loading/2");
        page.BatDauTaiDong();

        var text = page.LayKetQuaTaiDongKhongCho();
        Assert.That(text, Is.EqualTo("Hello World!"));
    }

    [Test]
    public void DynamicLoading_CoExplicitWait_HienThiHelloWorld()
    {
        page.MoTrang("https://the-internet.herokuapp.com/dynamic_loading/2");
        page.BatDauTaiDong();

        Assert.That(page.LayKetQuaTaiDongCoCho(), Is.EqualTo("Hello World!"));
    }
}
