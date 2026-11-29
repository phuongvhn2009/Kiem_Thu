using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class AlertAndIframeTests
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

    [Test]
    public void JsAlert_Accept_HienThiKetQuaDung()
    {
        page.MoTrang("https://the-internet.herokuapp.com/javascript_alerts");
        var alertText = page.MoJsAlert();
        Assert.That(alertText, Is.EqualTo("I am a JS Alert"));

        page.ChapNhanAlert();
        Assert.That(page.LayKetQuaAlert(), Is.EqualTo("You successfully clicked an alert"));
    }

    [Test]
    public void JsConfirm_Dismiss_HienThiKetQuaCancel()
    {
        page.MoTrang("https://the-internet.herokuapp.com/javascript_alerts");
        var alertText = page.MoJsConfirm();
        Assert.That(alertText, Is.EqualTo("I am a JS Confirm"));

        page.TuChoiConfirm();
        Assert.That(page.LayKetQuaAlert(), Is.EqualTo("You clicked: Cancel"));
    }

    [Test]
    public void JsPrompt_SendKeysVaAccept_HienThiChuoiDaNhap()
    {
        page.MoTrang("https://the-internet.herokuapp.com/javascript_alerts");
        var alertText = page.MoJsPrompt();
        Assert.That(alertText, Is.EqualTo("I am a JS prompt"));

        page.NhapVaChapNhanPrompt("Hello Lab 3");
        Assert.That(page.LayKetQuaAlert(), Is.EqualTo("You entered: Hello Lab 3"));
    }

    [Test]
    public void Iframe_GoChuVaQuayVeDefaultContent()
    {
        page.MoTrang("https://the-internet.herokuapp.com/iframe");
        var noiDung = page.NhapNoiDungVaoIframe("Hello Lab 3");
        Assert.That(noiDung, Is.EqualTo("Hello Lab 3"));

        Assert.That(page.LayTieuDeTrangChinh(), Does.Contain("iFrame"));
    }
}
