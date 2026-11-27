using Microsoft.AspNetCore.Http;

namespace PersonalResearchAssistantV5.Services;

public sealed class PdfStorageService : IPdfStorageService
{
    public const long MaxFileSizeBytes = 20 * 1024 * 1024;

    private readonly IWebHostEnvironment _environment;
    private readonly string _uploadRoot;

    public PdfStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
        _uploadRoot = Path.Combine(environment.ContentRootPath, "App_Data", "uploads");
    }

    public async Task<PdfUploadResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length == 0)
        {
            throw new PdfUploadException("Choose a PDF that is not empty.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new PdfUploadException("The PDF is larger than the 20 MB upload limit.");
        }

        var originalFileName = SanitizeFileName(file.FileName);
        if (!string.Equals(Path.GetExtension(originalFileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new PdfUploadException("Only PDF files are supported.");
        }

        var signature = new byte[5];
        await using (var signatureStream = file.OpenReadStream())
        {
            var bytesRead = await signatureStream.ReadAsync(signature.AsMemory(0, signature.Length), cancellationToken);
            if (bytesRead != signature.Length || !signature.AsSpan().SequenceEqual("%PDF-"u8))
            {
                throw new PdfUploadException("This file does not appear to be a valid PDF.");
            }
        }

        Directory.CreateDirectory(_uploadRoot);

        var storedFileName = $"{Guid.NewGuid():N}.pdf";
        var destination = Path.Combine(_uploadRoot, storedFileName);

        try
        {
            await using var input = file.OpenReadStream();
            await using var output = new FileStream(
                destination,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan);
            await input.CopyToAsync(output, cancellationToken);
        }
        catch
        {
            if (File.Exists(destination))
            {
                File.Delete(destination);
            }

            throw;
        }

        return new PdfUploadResult(originalFileName, storedFileName, file.Length);
    }

    public string? ResolvePath(string storedPath)
    {
        if (string.IsNullOrWhiteSpace(storedPath))
        {
            return null;
        }

        var safeFileName = Path.GetFileName(storedPath);
        var privatePath = Path.Combine(_uploadRoot, safeFileName);
        if (File.Exists(privatePath))
        {
            return privatePath;
        }

        // Compatibility with files created by earlier versions in wwwroot/uploads.
        var legacyRoot = Path.GetFullPath(_environment.WebRootPath + Path.DirectorySeparatorChar);
        var legacyRelativePath = storedPath
            .TrimStart('/', '\\')
            .Replace('/', Path.DirectorySeparatorChar)
            .Replace('\\', Path.DirectorySeparatorChar);
        var legacyPath = Path.GetFullPath(Path.Combine(legacyRoot, legacyRelativePath));

        return legacyPath.StartsWith(legacyRoot, StringComparison.OrdinalIgnoreCase) && File.Exists(legacyPath)
            ? legacyPath
            : null;
    }

    public void Delete(string storedPath)
    {
        var path = ResolvePath(storedPath);
        if (path is not null)
        {
            File.Delete(path);
        }
    }

    private static string SanitizeFileName(string fileName)
    {
        var safeName = Path.GetFileName(fileName).Trim();
        safeName = string.Concat(safeName.Where(character => !char.IsControl(character)));

        if (safeName.Length > 180)
        {
            safeName = safeName[..176] + ".pdf";
        }

        return string.IsNullOrWhiteSpace(safeName) ? "research-paper.pdf" : safeName;
    }
}
