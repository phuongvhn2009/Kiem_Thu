using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests.Pages;

public class InventoryPage : BasePage
{
    private readonly By title = By.CssSelector("[data-test='title']");
    private readonly By sortDropdown = By.ClassName("product_sort_container");
    private readonly By inventoryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By itemName = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By itemButton = By.TagName("button");
    private readonly By cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds)
    {
    }

    public bool DaHienThi()
    {
        try
        {
            return new WebDriverWait(Driver, TimeSpan.FromSeconds(Math.Min(TimeoutSeconds, 3))).Until(d =>
                d.Url.EndsWith("/inventory.html", StringComparison.Ordinal) &&
                d.FindElements(title).Any(e => e.Displayed && e.Text == "Products"));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string LayTieuDe() => Tim(title).Text;

    public IReadOnlyList<(string Ten, string Gia)> LayDanhSachSanPham()
    {
        Tim(title);
        return Driver.FindElements(inventoryItems)
            .Select(item => (
                item.FindElement(itemName).Text,
                item.FindElement(itemPrice).Text))
            .ToArray();
    }

    public InventoryPage SapXep(string value)
    {
        new SelectElement(Tim(sortDropdown)).SelectByValue(value);
        return this;
    }

    public IReadOnlyList<decimal> LayDanhSachGia() => LayDanhSachSanPham()
        .Select(p => decimal.Parse(p.Gia.TrimStart('$'), CultureInfo.InvariantCulture))
        .ToArray();

    public InventoryPage ThemVaoGio(string tenSanPham)
    {
        Tim(title);
        var card = Wait.Until(d =>
        {
            try
            {
                return d.FindElements(inventoryItems)
                    .FirstOrDefault(e => e.FindElement(itemName).Text == tenSanPham);
            }
            catch (NoSuchElementException) { return null; }
            catch (StaleElementReferenceException) { return null; }
        })!;

        card.FindElement(itemButton).Click();
        return this;
    }

    public int LaySoLuongBadge()
    {
        Tim(cartLink);
        var badges = Driver.FindElements(cartBadge);
        return badges.Count == 0 ? 0 : int.Parse(badges[0].Text, CultureInfo.InvariantCulture);
    }

    public CartPage MoGioHang()
    {
        Tim(cartLink).Click();
        return new CartPage(Driver, TimeoutSeconds);
    }
}
