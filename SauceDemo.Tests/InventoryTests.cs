using System.Globalization;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests;

[TestFixture]
public class InventoryTests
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
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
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

    [Test]
    public void SapXepGiaTangDan_DanhSachGiaThucSuTangDan()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        var dropdown = wait.Until(d => d.FindElement(By.ClassName("product_sort_container")));
        new SelectElement(dropdown).SelectByValue("lohi");

        var giaElements = driver.FindElements(By.ClassName("inventory_item_price"));
        var prices = giaElements
            .Select(e => decimal.Parse(e.Text.TrimStart('$'), CultureInfo.InvariantCulture))
            .ToList();

        Assert.That(prices, Has.Count.EqualTo(6));
        var expected = prices.OrderBy(p => p).ToList();
        Assert.That(prices, Is.EqualTo(expected));
    }
}
