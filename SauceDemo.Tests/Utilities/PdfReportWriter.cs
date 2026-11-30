using System.Globalization;
using System.Text;

namespace SauceDemo.Tests.Utilities;

public static class PdfReportWriter
{
    public static void Write(string path, IReadOnlyList<TestRunRecord> records, string browser, string baseUrl)
    {
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count - passed;

        var lines = new List<string>
        {
            "BAO CAO KIEM THU TU DONG - SAUCEDEMO.TESTS",
            $"Browser: {browser} | BaseUrl: {baseUrl} | Total: {records.Count} | PASS: {passed} | FAIL: {failed}",
            "------------------------------------------------------------------------------------------------------",
            "Trang thai | Thoi gian | Ca test | Fixture | URL"
        };

        foreach (var r in records)
        {
            var err = string.IsNullOrEmpty(r.ErrorMessage) ? "" : $" | Loi: {Truncate(r.ErrorMessage, 48)}";
            lines.Add($"{r.Status,-4} | {r.DurationMs,5}ms | {Truncate(r.TestName, 34),-34} | {r.FixtureName,-18} | {r.Url}{err}");
        }

        const int linesPerPage = 32;
        var pages = lines.Chunk(linesPerPage).ToArray();
        if (pages.Length == 0) pages = new[] { Array.Empty<string>() };

        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "", // placeholder for /Pages
            "<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>"
        };

        var pageIds = new List<int>();
        foreach (var pageLines in pages)
        {
            var content = BuildContentStream(pageLines);
            var contentId = objects.Count + 1;
            objects.Add($"<< /Length {Encoding.ASCII.GetByteCount(content)} >>\nstream\n{content}\nendstream");

            var pageId = objects.Count + 1;
            pageIds.Add(pageId);
            objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 842 595] /Resources << /Font << /F1 3 0 R >> >> /Contents {contentId} 0 R >>");
        }

        objects[1] = $"<< /Type /Pages /Count {pageIds.Count} /Kids [{string.Join(" ", pageIds.Select(id => $"{id} 0 R"))}] >>";

        using var ms = new MemoryStream();
        void WriteAscii(string s) => ms.Write(Encoding.ASCII.GetBytes(s));

        WriteAscii("%PDF-1.4\n");
        var offsets = new List<long> { 0 };
        for (var i = 0; i < objects.Count; i++)
        {
            offsets.Add(ms.Position);
            WriteAscii($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }

        var xrefPos = ms.Position;
        WriteAscii($"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        for (var i = 1; i <= objects.Count; i++)
            WriteAscii(string.Format(CultureInfo.InvariantCulture, "{0:D10} 00000 n \n", offsets[i]));
        WriteAscii($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF\n");

        File.WriteAllBytes(path, ms.ToArray());
    }

    private static string BuildContentStream(IEnumerable<string> pageLines)
    {
        var sb = new StringBuilder();
        sb.Append("BT\n/F1 9 Tf\n");
        var y = 560;
        foreach (var raw in pageLines)
        {
            var safe = EscapePdfAscii(raw);
            sb.Append($"1 0 0 1 30 {y} Tm ({safe}) Tj\n");
            y -= 15;
        }
        sb.Append("ET");
        return sb.ToString();
    }

    private static string EscapePdfAscii(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            var c = ch <= 126 && ch >= 32 ? ch : '?';
            if (c is '(' or ')' or '\\') sb.Append('\\');
            sb.Append(c);
        }
        return sb.ToString();
    }

    private static string Truncate(string s, int max) => s.Length <= max ? s : s[..(max - 3)] + "...";
}
