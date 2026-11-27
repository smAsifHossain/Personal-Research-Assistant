namespace PersonalResearchAssistantV5.Services;

public interface IPdfAnalysisService
{
    PdfAnalysisResult Analyze(string filePath);
}

public sealed record PdfAnalysisResult(
    string Text,
    string Title,
    string Author,
    string PublicationDate,
    IReadOnlyDictionary<string, int> Keywords,
    int PageCount,
    bool WasTruncated);
