using System.Collections.Concurrent;

namespace SauceDemo.Tests.Utilities;

public record TestRunRecord(
    string TestName,
    string FixtureName,
    string Categories,
    string Scenario,
    string Url,
    string Status,
    long DurationMs,
    string ErrorMessage,
    string ScreenshotPath,
    DateTime FinishedAt);

public static class TestReportCollector
{
    private static readonly ConcurrentBag<TestRunRecord> Records = new();
    private static readonly object ExportLock = new();

    public static int Count => Records.Count;

    public static void Reset() => Records.Clear();

    public static void Record(TestRunRecord record) => Records.Add(record);

    public static (string HtmlPath, string ExcelPath, string PdfPath) ExportAll(
        string reportDir, string browser, string baseUrl)
    {
        lock (ExportLock)
        {
            Directory.CreateDirectory(reportDir);
            var ordered = Records
                .OrderBy(r => r.FinishedAt)
                .ThenBy(r => r.FixtureName, StringComparer.Ordinal)
                .ThenBy(r => r.TestName, StringComparer.Ordinal)
                .ToArray();

            var htmlPath = Path.Combine(reportDir, "ketqua-baocao.html");
            var excelPath = Path.Combine(reportDir, "ketqua-baocao.xlsx");
            var pdfPath = Path.Combine(reportDir, "ketqua-baocao.pdf");

            HtmlReportWriter.Write(htmlPath, ordered, browser, baseUrl);
            ExcelReportWriter.Write(excelPath, ordered, browser, baseUrl);
            PdfReportWriter.Write(pdfPath, ordered, browser, baseUrl);
            return (htmlPath, excelPath, pdfPath);
        }
    }
}
