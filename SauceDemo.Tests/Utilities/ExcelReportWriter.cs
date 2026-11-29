using System.IO.Compression;
using System.Security;
using System.Text;

namespace SauceDemo.Tests.Utilities;

public static class ExcelReportWriter
{
    public static void Write(string path, IReadOnlyList<TestRunRecord> records, string browser, string baseUrl)
    {
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count - passed;

        var rows = new List<string[]>
        {
            new[] { "Bao cao kiem thu", "SauceDemo.Tests", "Browser", browser, "BaseUrl", baseUrl },
            new[] { "Tong so ca", records.Count.ToString(), "PASS", passed.ToString(), "FAIL", failed.ToString() },
            Array.Empty<string>(),
            new[] { "Ca test", "Fixture", "Category", "Trang thai", "Thoi gian (ms)", "URL", "Loi", "Anh loi" }
        };

        foreach (var r in records)
        {
            rows.Add(new[]
            {
                r.TestName, r.FixtureName, r.Categories, r.Status,
                r.DurationMs.ToString(), r.Url, r.ErrorMessage,
                string.IsNullOrEmpty(r.ScreenshotPath) ? "" : Path.GetFileName(r.ScreenshotPath)
            });
        }

        var sheetXml = BuildSheetXml(rows);
        if (File.Exists(path)) File.Delete(path);
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        AddEntry(zip, "[Content_Types].xml", ContentTypesXml);
        AddEntry(zip, "_rels/.rels", RootRelsXml);
        AddEntry(zip, "xl/workbook.xml", WorkbookXml);
        AddEntry(zip, "xl/_rels/workbook.xml.rels", WorkbookRelsXml);
        AddEntry(zip, "xl/worksheets/sheet1.xml", sheetXml);
    }

    private static string BuildSheetXml(IReadOnlyList<string[]> rows)
    {
        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");
        for (var r = 0; r < rows.Count; r++)
        {
            sb.Append($"<row r=\"{r + 1}\">");
            for (var c = 0; c < rows[r].Length; c++)
            {
                var cellRef = $"{(char)('A' + c)}{r + 1}";
                var text = SecurityElement.Escape(rows[r][c]) ?? "";
                sb.Append($"<c r=\"{cellRef}\" t=\"inlineStr\"><is><t>{text}</t></is></c>");
            }
            sb.Append("</row>");
        }
        sb.Append("</sheetData></worksheet>");
        return sb.ToString();
    }

    private static void AddEntry(ZipArchive zip, string name, string content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    private const string ContentTypesXml =
        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
        "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
        "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
        "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
        "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
        "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
        "</Types>";

    private const string RootRelsXml =
        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
        "</Relationships>";

    private const string WorkbookXml =
        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
        "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
        "<sheets><sheet name=\"KetQuaKiemThu\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>";

    private const string WorkbookRelsXml =
        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
        "</Relationships>";
}
