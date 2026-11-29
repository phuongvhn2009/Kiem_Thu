using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests;

[TestFixture]
public class AlertAndIframeTests
{
    private IWebDriver driver = null!;
    private WebDriverWait wait = null!;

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
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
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

    private IAlert ChoAlert() => wait.Until(d =>
    {
        try { return d.SwitchTo().Alert(); }
        catch (NoAlertPresentException) { return null; }
    })!;

    [Test]
    public void JsAlert_Accept_HienThiKetQuaDung()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");
        wait.Until(d => d.FindElement(By.CssSelector("button[onclick='jsAlert()']"))).Click();

        var alert = ChoAlert();
        Assert.That(alert.Text, Is.EqualTo("I am a JS Alert"));
        alert.Accept();

        var ketQua = wait.Until(d => d.FindElement(By.Id("result"))).Text;
        Assert.That(ketQua, Is.EqualTo("You successfully clicked an alert"));
    }

    [Test]
    public void JsConfirm_Dismiss_HienThiKetQuaCancel()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");
        wait.Until(d => d.FindElement(By.CssSelector("button[onclick='jsConfirm()']"))).Click();

        var alert = ChoAlert();
        Assert.That(alert.Text, Is.EqualTo("I am a JS Confirm"));
        alert.Dismiss();

        var ketQua = wait.Until(d => d.FindElement(By.Id("result"))).Text;
        Assert.That(ketQua, Is.EqualTo("You clicked: Cancel"));
    }

    [Test]
    public void JsPrompt_SendKeysVaAccept_HienThiChuoiDaNhap()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");
        wait.Until(d => d.FindElement(By.CssSelector("button[onclick='jsPrompt()']"))).Click();

        var alert = ChoAlert();
        Assert.That(alert.Text, Is.EqualTo("I am a JS prompt"));
        alert.SendKeys("Hello Lab 3");
        alert.Accept();

        var ketQua = wait.Until(d => d.FindElement(By.Id("result"))).Text;
        Assert.That(ketQua, Is.EqualTo("You entered: Hello Lab 3"));
    }

    [Test]
    public void Iframe_GoChuVaQuayVeDefaultContent()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/iframe");
        wait.Until(d => d.FindElement(By.Id("mce_0_ifr")));

        driver.SwitchTo().Frame("mce_0_ifr");
        try
        {
            var editor = wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.Id("tinymce"));
                    return el.Displayed && el.Enabled && !string.IsNullOrWhiteSpace(el.Text) ? el : null;
                }
                catch (StaleElementReferenceException) { return null; }
            })!;
            new Actions(driver)
                .Click(editor)
                .KeyDown(Keys.Control)
                .SendKeys("a")
                .KeyUp(Keys.Control)
                .SendKeys(Keys.Backspace)
                .SendKeys("Hello Lab 3")
                .Perform();
            wait.Until(_ => editor.Text.Trim() == "Hello Lab 3");
            Assert.That(editor.Text.Trim(), Is.EqualTo("Hello Lab 3"));
        }
        finally
        {
            driver.SwitchTo().DefaultContent();
        }

        var tieuDe = wait.Until(d => d.FindElement(By.TagName("h3"))).Text;
        Assert.That(tieuDe, Does.Contain("iFrame"));
    }
}
