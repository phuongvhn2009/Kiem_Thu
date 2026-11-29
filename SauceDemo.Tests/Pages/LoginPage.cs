using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class LoginPage : BasePage
{
    private readonly By username = By.Id("user-name");
    private readonly By password = By.Id("password");
    private readonly By loginButton = By.Id("login-button");
    private readonly By errorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds)
    {
    }

    public string TieuDeTrang => Driver.Title;

    public void MoTrang(string url)
    {
        Driver.Navigate().GoToUrl(url);
        Tim(username);
    }

    public InventoryPage DangNhap(string tk, string mk)
    {
        var userInput = Tim(username);
        if (!string.IsNullOrEmpty(tk)) userInput.SendKeys(tk);

        var passInput = Tim(password);
        if (!string.IsNullOrEmpty(mk)) passInput.SendKeys(mk);

        Tim(loginButton).Click();
        return new InventoryPage(Driver, TimeoutSeconds);
    }

    public string LayThongBaoLoi() => Tim(errorMessage).Text;
}
