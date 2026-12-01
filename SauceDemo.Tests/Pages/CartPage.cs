using System.Globalization;
using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class CartPage : BasePage
{
    private readonly By cartItem = By.CssSelector("[data-test='inventory-item']");
    private readonly By itemName = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By itemRemoveButton = By.TagName("button");
    private readonly By cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By checkoutButton = By.Id("checkout");

    public CartPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds)
    {
    }

    public IReadOnlyList<string> LayTenSanPham()
    {
        Tim(checkoutButton);
        return Driver.FindElements(itemName).Select(e => e.Text).ToArray();
    }

    public IReadOnlyList<string> LayGiaSanPham()
    {
        Tim(checkoutButton);
        return Driver.FindElements(itemPrice).Select(e => e.Text).ToArray();
    }

    public CartPage XoaSanPham(string tenSanPham)
    {
        Tim(checkoutButton);
        var item = Wait.Until(d =>
        {
            try
            {
                return d.FindElements(cartItem)
                    .FirstOrDefault(e => e.FindElement(itemName).Text == tenSanPham);
            }
            catch (NoSuchElementException) { return null; }
            catch (StaleElementReferenceException) { return null; }
        })!;

        item.FindElement(itemRemoveButton).Click();

        Wait.Until(d =>
        {
            try
            {
                return d.FindElements(cartItem)
                    .All(e => e.FindElement(itemName).Text != tenSanPham);
            }
            catch (StaleElementReferenceException) { return false; }
        });
        return this;
    }

    public int LaySoLuongBadge()
    {
        Tim(checkoutButton);
        var badges = Driver.FindElements(cartBadge);
        return badges.Count == 0 ? 0 : int.Parse(badges[0].Text, CultureInfo.InvariantCulture);
    }

    public CheckoutPage Checkout()
    {
        Tim(checkoutButton).Click();
        return new CheckoutPage(Driver, TimeoutSeconds);
    }
}
