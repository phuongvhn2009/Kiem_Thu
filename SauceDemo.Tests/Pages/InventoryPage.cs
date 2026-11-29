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

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds)
    {
    }

    public bool DaHienThi()
    {
        var heading = Tim(title);
        return heading.Displayed && heading.Text == "Products";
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
}
