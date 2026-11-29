using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class LoginTests
{
    private IWebDriver driver = null!;
    private LoginPage loginPage = null!;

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
        loginPage = new LoginPage(driver);
        loginPage.MoTrang("https://www.saucedemo.com/");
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
        TestContext.Out.WriteLine(loginPage.TieuDeTrang);
        Assert.That(loginPage.TieuDeTrang, Is.EqualTo("Swag Labs"));
        Assert.That(loginPage.Url, Does.StartWith("https://www.saucedemo.com"));
    }

    [Test]
    public void DangNhapThanhCong_VaoTrangSanPham()
    {
        var inventoryPage = loginPage.DangNhap("standard_user", "secret_sauce");

        Assert.That(inventoryPage.DaHienThi(), Is.True);
        Assert.That(inventoryPage.Url, Does.EndWith("/inventory.html"));
        Assert.That(inventoryPage.LayTieuDe(), Is.EqualTo("Products"));
    }

    [Test]
    public void DangNhapSaiMatKhau_HienThiThongBaoLoi()
    {
        loginPage.DangNhap("standard_user", "wrong_password");

        Assert.That(
            loginPage.LayThongBaoLoi(),
            Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
    }

    [Test]
    public void DangNhapTaiKhoanBiKhoa_HienThiThongBaoLoi()
    {
        loginPage.DangNhap("locked_out_user", "secret_sauce");

        Assert.That(
            loginPage.LayThongBaoLoi(),
            Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
    }

    [Test]
    public void DangNhapBoTrongUsername_HienThiThongBaoLoi()
    {
        loginPage.DangNhap("", "secret_sauce");

        Assert.That(
            loginPage.LayThongBaoLoi(),
            Is.EqualTo("Epic sadface: Username is required"));
    }
}
