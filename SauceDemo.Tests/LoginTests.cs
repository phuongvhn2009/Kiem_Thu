using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Tests;

[TestFixture]
public class LoginTests
{
    private IWebDriver driver = null!;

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
        driver.Navigate().GoToUrl("https://www.saucedemo.com/");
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
    public void MoTrangChu_HienThiTieuDeSwagLabs()
    {
        TestContext.Out.WriteLine(driver.Title);
        Assert.That(driver.Title, Is.EqualTo("Swag Labs"));
        Assert.That(driver.Url, Does.StartWith("https://www.saucedemo.com"));
    }

    [Test]
    public void DangNhapThanhCong_VaoTrangSanPham()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        Assert.That(driver.Url, Does.EndWith("/inventory.html"));
        Assert.That(driver.FindElement(By.CssSelector("[data-test='title']")).Text, Is.EqualTo("Products"));
    }

    [Test]
    public void DangNhapSaiMatKhau_HienThiThongBaoLoi()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        driver.FindElement(By.Id("password")).SendKeys("wrong_password");
        driver.FindElement(By.Id("login-button")).Click();

        var loi = driver.FindElement(By.CssSelector("[data-test='error']")).Text;
        Assert.That(loi, Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
    }

    [Test]
    public void DangNhapTaiKhoanBiKhoa_HienThiThongBaoLoi()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("locked_out_user");
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        var loi = driver.FindElement(By.CssSelector("[data-test='error']")).Text;
        Assert.That(loi, Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
    }

    [Test]
    public void DangNhapBoTrongUsername_HienThiThongBaoLoi()
    {
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        var loi = driver.FindElement(By.CssSelector("[data-test='error']")).Text;
        Assert.That(loi, Is.EqualTo("Epic sadface: Username is required"));
    }
}
