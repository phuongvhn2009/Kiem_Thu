using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Tests;

[TestFixture]
public class InventoryTests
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
        driver?.Quit();
        driver?.Dispose();
    }

    [Test]
    public void TrangSanPham_HienThiDu6SanPhamCoTenVaGia()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        Assert.That(driver.Url, Does.EndWith("/inventory.html"));

        var items = driver.FindElements(By.CssSelector("[data-test='inventory-item']"));
        Assert.That(items, Has.Count.EqualTo(6));

        var tenSanPham = new List<string>();
        foreach (var item in items)
        {
            var ten = item.FindElement(By.CssSelector("[data-test='inventory-item-name']")).Text;
            var gia = item.FindElement(By.CssSelector("[data-test='inventory-item-price']")).Text;
            TestContext.Out.WriteLine($"{ten}: {gia}");

            Assert.That(ten, Is.Not.Empty);
            Assert.That(gia, Does.StartWith("$"));
            tenSanPham.Add(ten);
        }

        Assert.That(tenSanPham, Does.Contain("Sauce Labs Backpack"));
    }
}
