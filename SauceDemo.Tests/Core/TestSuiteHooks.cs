using NUnit.Framework;
using SauceDemo.Tests.Config;
using SauceDemo.Tests.Utilities;

namespace SauceDemo.Tests;

[SetUpFixture]
public class TestSuiteHooks
{
    [OneTimeSetUp]
    public void BeforeSuite()
    {
        TestReportCollector.Reset();
        Log.Info("SUITE START SauceDemo.Tests");
    }

    [OneTimeTearDown]
    public void AfterSuite()
    {
        if (TestReportCollector.Count == 0) return;

        var cfg = ConfigReader.Load();
        var reportDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "reports");
        var exported = TestReportCollector.ExportAll(reportDir, cfg.Browser, cfg.BaseUrl);
        Log.Info($"SUITE END | HTML={exported.HtmlPath} | Excel={exported.ExcelPath} | PDF={exported.PdfPath}");
    }
}
