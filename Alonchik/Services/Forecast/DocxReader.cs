using System.IO.Compression;
using System.Xml.Linq;

namespace WebApplication1.Services.Forecast;

/// <summary>מוציא את הטקסט מקובץ Word (docx). הקובץ לא נשמר.</summary>
public static class DocxReader
{
    private const long MaxXmlBytes = 5 * 1024 * 1024;
    private static readonly XNamespace W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <exception cref="InvalidDataException">הקובץ אינו מסמך Word תקין, או גדול מדי.</exception>
    public static string ReadText(Stream file)
    {
        using var zip = new ZipArchive(file, ZipArchiveMode.Read);
        var entry = zip.GetEntry("word/document.xml") ?? throw new InvalidDataException("Not a Word document.");
        if (entry.Length > MaxXmlBytes) throw new InvalidDataException("Document is too large.");

        using var xml = entry.Open();
        var paragraphs = XDocument.Load(xml).Descendants(W + "p")
            .Select(p => string.Concat(p.Descendants().Select(e =>
                e.Name == W + "t" ? e.Value :
                e.Name == W + "tab" ? " " :
                e.Name == W + "br" ? "\n" : "")));

        return string.Join("\n", paragraphs);
    }
}
