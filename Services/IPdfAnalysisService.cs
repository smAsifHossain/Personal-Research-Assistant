namespace PersonalResearchAssistantV5.Services;

public interface IPdfAnalysisService
{
    PdfAnalysisResult Analyze(string filePath);
    PdfAnalysisResult Analyze(byte[] content);
}

public sealed record PdfAnalysisResult(
    string Text,
    string Title,
    string Author,
    string PublicationDate,
    IReadOnlyDictionary<string, int> Keywords,
    int PageCount,
    bool WasTruncated,
    IReadOnlyList<PdfPageText> Pages);

public sealed record PdfPageText(int Number, string Text);
