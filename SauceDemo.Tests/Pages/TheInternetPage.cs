using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace SauceDemo.Tests.Pages;

public class TheInternetPage : BasePage
{
    private readonly By startButton = By.CssSelector("#start button");
    private readonly By finishText = By.Id("finish");
    private readonly By alertButton = By.CssSelector("button[onclick='jsAlert()']");
    private readonly By confirmButton = By.CssSelector("button[onclick='jsConfirm()']");
    private readonly By promptButton = By.CssSelector("button[onclick='jsPrompt()']");
    private readonly By resultText = By.Id("result");
    private readonly By iframeEditor = By.Id("mce_0_ifr");
    private readonly By editorBody = By.Id("tinymce");
    private readonly By heading = By.TagName("h3");
    private readonly string baseUrl;

    public TheInternetPage(IWebDriver driver, int timeoutSeconds, string baseUrl) : base(driver, timeoutSeconds)
    {
        this.baseUrl = baseUrl;
    }

    public void MoTrang(string duongDan) => Driver.Navigate().GoToUrl(new Uri(new Uri(baseUrl), duongDan));

    public void BatDauTaiDong() => Tim(startButton).Click();

    public string LayKetQuaTaiDongKhongCho() => Driver.FindElement(finishText).Text;

    public string LayKetQuaTaiDongCoCho() => Wait.Until(d =>
    {
        var el = d.FindElement(finishText);
        return el.Displayed && !string.IsNullOrWhiteSpace(el.Text) ? el.Text : null;
    })!;

    private IAlert ChoAlert() => Wait.Until(d =>
    {
        try { return d.SwitchTo().Alert(); }
        catch (NoAlertPresentException) { return null; }
    })!;

    public string MoJsAlert()
    {
        Tim(alertButton).Click();
        return ChoAlert().Text ?? "";
    }

    public string MoJsConfirm()
    {
        Tim(confirmButton).Click();
        return ChoAlert().Text ?? "";
    }

    public string MoJsPrompt()
    {
        Tim(promptButton).Click();
        return ChoAlert().Text ?? "";
    }

    public void ChapNhanAlert() => ChoAlert().Accept();

    public void TuChoiConfirm() => ChoAlert().Dismiss();

    public void NhapVaChapNhanPrompt(string noiDung)
    {
        var alert = ChoAlert();
        alert.SendKeys(noiDung);
        alert.Accept();
    }

    public string LayKetQuaAlert() => Tim(resultText).Text;

    public string NhapNoiDungVaoIframe(string noiDung)
    {
        Tim(iframeEditor);
        Driver.SwitchTo().Frame("mce_0_ifr");
        try
        {
            var editor = Wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(editorBody);
                    return el.Displayed && el.Enabled && !string.IsNullOrWhiteSpace(el.Text) ? el : null;
                }
                catch (StaleElementReferenceException) { return null; }
            })!;
            new Actions(Driver)
                .Click(editor)
                .KeyDown(Keys.Control)
                .SendKeys("a")
                .KeyUp(Keys.Control)
                .SendKeys(Keys.Backspace)
                .SendKeys(noiDung)
                .Perform();
            Wait.Until(_ => editor.Text.Trim() == noiDung);
            return editor.Text.Trim();
        }
        finally
        {
            Driver.SwitchTo().DefaultContent();
        }
    }

    public string LayTieuDeTrangChinh() => Tim(heading).Text;
}
