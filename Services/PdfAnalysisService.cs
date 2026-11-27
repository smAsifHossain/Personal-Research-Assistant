using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace PersonalResearchAssistantV5.Services;

public sealed partial class PdfAnalysisService : IPdfAnalysisService
{
    private const int MaximumExtractedCharacters = 1_000_000;

    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "about", "after", "also", "among", "and", "are", "because", "been", "before", "being", "between",
        "both", "but", "can", "could", "did", "does", "each", "for", "from", "had", "has", "have", "here",
        "how", "into", "its", "may", "more", "most", "not", "our", "over", "paper", "research", "results",
        "should", "such", "than", "that", "the", "their", "there", "these", "they", "this", "those", "through",
        "under", "using", "was", "were", "when", "where", "which", "while", "will", "with", "would", "you"
    };

    public PdfAnalysisResult Analyze(string filePath)
    {
        using var reader = new PdfReader(filePath);
        using var document = new PdfDocument(reader);
        var text = new StringBuilder(Math.Min(MaximumExtractedCharacters, 64_000));
        var firstPageText = string.Empty;
        var wasTruncated = false;

        for (var pageNumber = 1; pageNumber <= document.GetNumberOfPages(); pageNumber++)
        {
            var pageText = PdfTextExtractor.GetTextFromPage(document.GetPage(pageNumber));
            if (pageNumber == 1)
            {
                firstPageText = pageText;
            }

            var remainingCapacity = MaximumExtractedCharacters - text.Length;
            if (remainingCapacity <= 0)
            {
                wasTruncated = true;
                break;
            }

            if (pageText.Length > remainingCapacity)
            {
                text.Append(pageText.AsSpan(0, remainingCapacity));
                wasTruncated = true;
                break;
            }

            text.AppendLine(pageText);
            text.AppendLine();
        }

        var metadata = document.GetDocumentInfo();
        var title = CleanMetadata(metadata.GetTitle()) ?? DetectTitle(firstPageText);
        var author = CleanMetadata(metadata.GetAuthor()) ?? DetectAuthor(firstPageText);
        var publicationDate = FormatPdfDate(CleanMetadata(metadata.GetMoreInfo("CreationDate")));
        var extractedText = text.ToString().Trim();

        return new PdfAnalysisResult(
            string.IsNullOrWhiteSpace(extractedText) ? "No selectable text was found in this PDF." : extractedText,
            title,
            author,
            publicationDate,
            ExtractKeywords(extractedText),
            document.GetNumberOfPages(),
            wasTruncated);
    }

    private static string? CleanMetadata(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string DetectTitle(string firstPageText)
    {
        var candidate = GetLines(firstPageText)
            .FirstOrDefault(line => line.Length is >= 8 and <= 240 && !line.Contains('@'));
        return candidate ?? "Title not available";
    }

    private static string DetectAuthor(string firstPageText)
    {
        foreach (var line in GetLines(firstPageText).Take(20))
        {
            var match = AuthorLineRegex().Match(line);
            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }
        }

        return "Author not available";
    }

    private static IEnumerable<string> GetLines(string value) => value
        .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Where(line => !string.IsNullOrWhiteSpace(line));

    private static IReadOnlyDictionary<string, int> ExtractKeywords(string text) => WordRegex()
        .Matches(text.ToLowerInvariant())
        .Select(match => match.Value.Trim('\'', '-'))
        .Where(word => word.Length > 3 && !StopWords.Contains(word))
        .GroupBy(word => word, StringComparer.OrdinalIgnoreCase)
        .Select(group => new { Word = group.Key, Count = group.Count() })
        .OrderByDescending(item => item.Count)
        .ThenBy(item => item.Word, StringComparer.OrdinalIgnoreCase)
        .Take(12)
        .ToDictionary(item => item.Word, item => item.Count, StringComparer.OrdinalIgnoreCase);

    private static string FormatPdfDate(string? rawDate)
    {
        if (string.IsNullOrWhiteSpace(rawDate))
        {
            return "Date not available";
        }

        var value = rawDate.StartsWith("D:", StringComparison.OrdinalIgnoreCase) ? rawDate[2..] : rawDate;
        if (value.Length >= 8 && DateTime.TryParseExact(
                value[..8],
                "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedDate))
        {
            return parsedDate.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);
        }

        return rawDate;
    }

    [GeneratedRegex(@"^(?:by|authors?\s*[:\-])\s*(.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex AuthorLineRegex();

    [GeneratedRegex(@"[\p{L}][\p{L}\p{N}'-]{2,}")]
    private static partial Regex WordRegex();
}
