using System.Globalization;
using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage : BasePage
{
    private readonly By firstName = By.Id("first-name");
    private readonly By lastName = By.Id("last-name");
    private readonly By postalCode = By.Id("postal-code");
    private readonly By continueButton = By.Id("continue");
    private readonly By cancelButton = By.Id("cancel");
    private readonly By finishButton = By.Id("finish");
    private readonly By errorMessage = By.CssSelector("[data-test='error']");
    private readonly By itemTotal = By.CssSelector("[data-test='subtotal-label']");
    private readonly By tax = By.CssSelector("[data-test='tax-label']");
    private readonly By total = By.CssSelector("[data-test='total-label']");
    private readonly By completeHeader = By.CssSelector("[data-test='complete-header']");
    private readonly By cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds)
    {
    }

    public CheckoutPage DienThongTin(string ten, string ho, string maBuuChinh)
    {
        Nhap(firstName, ten);
        Nhap(lastName, ho);
        Nhap(postalCode, maBuuChinh);
        Tim(continueButton).Click();
        return this;
    }

    public string LayThongBaoLoi() => Tim(errorMessage).Text;

    public CartPage HuyBuocMot()
    {
        Tim(firstName);
        Tim(cancelButton).Click();
        return new CartPage(Driver, TimeoutSeconds);
    }

    public InventoryPage HuyBuocHai()
    {
        Tim(finishButton);
        Tim(cancelButton).Click();
        return new InventoryPage(Driver, TimeoutSeconds);
    }

    public decimal LayItemTotal() => DocSoTien(itemTotal);

    public decimal LayTax() => DocSoTien(tax);

    public decimal LayTotal() => DocSoTien(total);

    public CheckoutPage HoanTat()
    {
        Tim(finishButton).Click();
        return this;
    }

    public string LayTieuDeHoanTat() => Tim(completeHeader).Text;

    public int LaySoLuongBadge()
    {
        Tim(cartLink);
        var badges = Driver.FindElements(cartBadge);
        return badges.Count == 0 ? 0 : int.Parse(badges[0].Text, CultureInfo.InvariantCulture);
    }

    private void Nhap(By locator, string giaTri)
    {
        var input = Tim(locator);
        if (!string.IsNullOrEmpty(giaTri)) input.SendKeys(giaTri);
    }

    private decimal DocSoTien(By locator)
    {
        var text = Tim(locator).Text;
        var dollarIndex = text.IndexOf('$');
        if (dollarIndex < 0)
            throw new FormatException($"Khong tim thay ky tu '$' trong chuoi tien: '{text}'.");

        return decimal.Parse(text[(dollarIndex + 1)..], CultureInfo.InvariantCulture);
    }
}
