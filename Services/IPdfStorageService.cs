using Microsoft.AspNetCore.Http;

namespace PersonalResearchAssistantV5.Services;

public interface IPdfStorageService
{
    Task<PdfUploadResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);
    string? ResolvePath(string storedPath);
    void Delete(string storedPath);
}

public sealed record PdfUploadResult(string OriginalFileName, string StoredFileName, long SizeBytes);

public sealed class PdfUploadException : Exception
{
    public PdfUploadException(string message) : base(message)
    {
    }
}
