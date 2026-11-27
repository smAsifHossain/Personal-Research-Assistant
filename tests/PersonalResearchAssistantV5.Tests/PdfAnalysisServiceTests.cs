using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using PersonalResearchAssistantV5.Services;

namespace PersonalResearchAssistantV5.Tests;

public sealed class PdfAnalysisServiceTests : IDisposable
{
    private readonly string _testDirectory = Path.Combine(
        Path.GetTempPath(),
        "research-atlas-analysis-tests",
        Guid.NewGuid().ToString("N"));

    [Fact]
    public void Analyze_extracts_metadata_text_pages_and_keywords()
    {
        Directory.CreateDirectory(_testDirectory);
        var pdfPath = Path.Combine(_testDirectory, "paper.pdf");
        CreatePdf(pdfPath);

        var result = new PdfAnalysisService().Analyze(pdfPath);

        Assert.Equal("A Useful Research Paper", result.Title);
        Assert.Equal("Ada Researcher", result.Author);
        Assert.Equal(1, result.PageCount);
        Assert.Contains("image classification", result.Text, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(2, result.Keywords["neural"]);
        Assert.Equal(2, result.Keywords["networks"]);
        Assert.False(result.WasTruncated);
    }

    private static void CreatePdf(string path)
    {
        using var writer = new PdfWriter(path);
        using var pdf = new PdfDocument(writer);
        pdf.GetDocumentInfo()
            .SetTitle("A Useful Research Paper")
            .SetAuthor("Ada Researcher");

        using var document = new Document(pdf);
        document.Add(new Paragraph(
            "Neural networks improve image classification. Neural networks learn layered representations."));
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, recursive: true);
        }
    }
}
