using OpenQA.Selenium;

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

    public TheInternetPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds)
    {
    }

    public void MoTrang(string url) => Driver.Navigate().GoToUrl(url);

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
            var editor = Tim(editorBody);
            editor.Click();
            editor.SendKeys(Keys.Control + "a" + Keys.Null);
            editor.SendKeys(Keys.Delete);
            editor.SendKeys(noiDung);
            Wait.Until(_ => editor.Text == noiDung);
            return editor.Text;
        }
        finally
        {
            Driver.SwitchTo().DefaultContent();
        }
    }

    public string LayTieuDeTrangChinh() => Tim(heading).Text;
}
