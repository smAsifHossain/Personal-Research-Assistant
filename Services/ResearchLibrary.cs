using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PersonalResearchAssistantV5.Data;
using PersonalResearchAssistantV5.Models;

namespace PersonalResearchAssistantV5.Services;

// One web instance processes one PDF at a time to bound memory and storage usage.
public sealed class PaperIngestionGate
{
    internal SemaphoreSlim Lock { get; } = new(1, 1);
}

public sealed class ResearchLibrary(ApplicationDbContext db, IPdfAnalysisService analyzer,
    PaperIngestionGate gate, IConfiguration configuration, ILogger<ResearchLibrary> logger)
{
    private readonly long storageLimit = Math.Clamp(configuration.GetValue("Library:StorageLimitMiB", 100), 20, 150) * 1024L * 1024;

    public async Task<UserPdf> AddAsync(IFormFile file, string owner, CancellationToken token)
    {
        await EnterAsync(token);
        try
        {
            var name = await PdfStorageService.ValidateAsync(file, token);
            var bytes = new byte[(int)file.Length];
            await using var input = file.OpenReadStream();
            await input.ReadExactlyAsync(bytes, token);
            var hash = Convert.ToHexString(SHA256.HashData(bytes));
            var existing = await db.UserPdfs.FirstOrDefaultAsync(paper => paper.UserId == owner && paper.Sha256 == hash, token);
            if (existing is not null)
                return existing;

            var paper = new UserPdf
            {
                UserId = owner,
                FileName = name,
                FilePath = "",
                Sha256 = hash,
                StoredInDatabase = true,
                StorageBytes = bytes.Length
            };
            var used = await db.UserPdfs.SumAsync(item => item.StorageBytes, token);
            CheckStorage(used, paper.StorageBytes);
            ApplyIndex(paper, ReadPdf(() => analyzer.Analyze(bytes)));
            CheckStorage(used, paper.StorageBytes);

            await using var transaction = await db.Database.BeginTransactionAsync(token);
            db.UserPdfs.Add(paper);
            await db.SaveChangesAsync(token);
            db.PaperFiles.Add(new PaperFile { PaperId = paper.Id, Content = bytes });
            await db.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
            return paper;
        }
        finally
        {
            gate.Lock.Release();
        }
    }

    public async Task IndexLegacyAsync(UserPdf paper, string path, CancellationToken token)
    {
        await EnterAsync(token);
        try
        {
            await db.Entry(paper).ReloadAsync(token);
            if (db.Entry(paper).State == EntityState.Detached || paper.PageCount is not null)
                return;
            var used = await db.UserPdfs.SumAsync(item => item.StorageBytes, token);
            ApplyIndex(paper, ReadPdf(() => analyzer.Analyze(path)));
            CheckStorage(used, paper.StorageBytes);
            await db.SaveChangesAsync(token);
        }
        finally
        {
            gate.Lock.Release();
        }
    }

    private async Task EnterAsync(CancellationToken token)
    {
        if (!await gate.Lock.WaitAsync(0, token))
            throw new PdfUploadException("Another paper is being indexed. Try again in a moment.");
    }

    private void CheckStorage(long used, long incoming)
    {
        if (used + incoming > storageLimit)
            throw new PdfUploadException("The workspace storage limit has been reached. Remove a paper to free space.");
    }

    private PdfAnalysisResult ReadPdf(Func<PdfAnalysisResult> read)
    {
        try
        {
            return read();
        }
        catch (Exception error) when (error is not (OutOfMemoryException or OperationCanceledException))
        {
            logger.LogInformation("PDF indexing rejected a document ({ErrorType}).", error.GetType().Name);
            throw new PdfUploadException("This PDF could not be opened. It may be damaged or password-protected.");
        }
    }

    private static void ApplyIndex(UserPdf paper, PdfAnalysisResult analysis)
    {
        paper.Title ??= Metadata(analysis.Title, "Title not available");
        paper.Authors ??= Metadata(analysis.Author, "Author not available");
        paper.PageCount = analysis.PageCount;
        paper.IndexIsPartial = analysis.WasTruncated;
        paper.Pages = analysis.Pages.Where(page => page.Text.Length > 0)
            .Select(page => new PaperPage { Number = page.Number, Text = NormalizeSearchText(page.Text) }).ToList();
        paper.StorageBytes += paper.Pages.Sum(page => (long)Encoding.UTF8.GetByteCount(page.Text));
    }

    private static string? Metadata(string value, string missing) =>
        string.IsNullOrWhiteSpace(value) || value == missing ? null : value[..Math.Min(value.Length, 300)];

    public static string NormalizeSearchText(string text) => Regex.Replace(text.Trim(), @"\s+", " ");

    public static string Excerpt(string text, string query)
    {
        var match = text.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        var start = Math.Max(0, match - 85);
        var length = Math.Min(text.Length - start, 240);
        return (start > 0 ? "…" : "") + text.Substring(start, length).Trim() +
            (start + length < text.Length ? "…" : "");
    }
}
