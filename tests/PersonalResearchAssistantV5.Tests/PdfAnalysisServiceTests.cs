using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;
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
        Assert.Equal(2, result.PageCount);
        Assert.Equal(2, result.Pages[1].Number);
        Assert.Contains("Second page", result.Pages[1].Text);
        Assert.DoesNotContain("Second page", result.Pages[0].Text);
        Assert.Contains("image classification", result.Text, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(2, result.Keywords["neural"]);
        Assert.Equal(2, result.Keywords["networks"]);
        Assert.False(result.WasTruncated);
    }

    private static void CreatePdf(string path)
    {
        var document = new PdfDocumentBuilder();
        document.DocumentInformation.Title = "A Useful Research Paper";
        document.DocumentInformation.Author = "Ada Researcher";
        var font = document.AddStandard14Font(Standard14Font.Helvetica);
        document.AddPage(PageSize.A4).AddText("Neural networks improve image classification. Neural networks learn layered representations.",
            11, new PdfPoint(30, 700), font);
        document.AddPage(PageSize.A4).AddText("Second page evidence.", 11, new PdfPoint(30, 700), font);
        File.WriteAllBytes(path, document.Build());
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, recursive: true);
        }
    }
}
