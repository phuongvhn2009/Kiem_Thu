using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class InventoryTests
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
    public void TrangSanPham_HienThiDu6SanPhamCoTenVaGia()
    {
        var inventoryPage = loginPage.DangNhap("standard_user", "secret_sauce");

        Assert.That(inventoryPage.DaHienThi(), Is.True);
        Assert.That(inventoryPage.Url, Does.EndWith("/inventory.html"));

        var danhSach = inventoryPage.LayDanhSachSanPham();
        Assert.That(danhSach, Has.Count.EqualTo(6));

        foreach (var sp in danhSach)
        {
            TestContext.Out.WriteLine($"{sp.Ten}: {sp.Gia}");
            Assert.That(sp.Ten, Is.Not.Empty);
            Assert.That(sp.Gia, Does.StartWith("$"));
        }

        Assert.That(danhSach.Select(p => p.Ten), Does.Contain("Sauce Labs Backpack"));
    }

    [Test]
    public void SapXepGiaTangDan_DanhSachGiaThucSuTangDan()
    {
        var prices = loginPage.DangNhap("standard_user", "secret_sauce")
            .SapXep("lohi")
            .LayDanhSachGia();

        Assert.That(prices, Has.Count.EqualTo(6));
        Assert.That(prices, Is.Ordered);
    }
}
