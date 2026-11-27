using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using PersonalResearchAssistantV5.Services;
using System.Text;

namespace PersonalResearchAssistantV5.Tests;

public sealed class PdfStorageServiceTests : IDisposable
{
    private readonly string _testDirectory = Path.Combine(
        Path.GetTempPath(),
        "research-atlas-storage-tests",
        Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task SaveAsync_stores_valid_pdf_outside_web_root_with_random_name()
    {
        var service = CreateService();
        var file = CreateFile("My Paper.pdf", "%PDF-1.4\nminimal test payload");

        var result = await service.SaveAsync(file);

        Assert.Equal("My Paper.pdf", result.OriginalFileName);
        Assert.Matches("^[a-f0-9]{32}\\.pdf$", result.StoredFileName);
        var resolvedPath = service.ResolvePath(result.StoredFileName);
        Assert.NotNull(resolvedPath);
        Assert.StartsWith(Path.Combine(_testDirectory, "App_Data", "uploads"), resolvedPath, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Path.Combine(_testDirectory, "wwwroot"), resolvedPath, StringComparison.OrdinalIgnoreCase);

        service.Delete(result.StoredFileName);
        Assert.Null(service.ResolvePath(result.StoredFileName));
    }

    [Fact]
    public async Task SaveAsync_rejects_a_non_pdf_signature()
    {
        var service = CreateService();
        var file = CreateFile("pretend.pdf", "This is not a PDF");

        var exception = await Assert.ThrowsAsync<PdfUploadException>(() => service.SaveAsync(file));

        Assert.Contains("valid PDF", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SaveAsync_rejects_a_non_pdf_extension()
    {
        var service = CreateService();
        var file = CreateFile("notes.txt", "%PDF-1.4\nminimal test payload");

        var exception = await Assert.ThrowsAsync<PdfUploadException>(() => service.SaveAsync(file));

        Assert.Contains("Only PDF", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    private PdfStorageService CreateService()
    {
        Directory.CreateDirectory(_testDirectory);
        var webRoot = Path.Combine(_testDirectory, "wwwroot");
        Directory.CreateDirectory(webRoot);

        return new PdfStorageService(new TestWebHostEnvironment
        {
            ContentRootPath = _testDirectory,
            WebRootPath = webRoot,
            ContentRootFileProvider = new PhysicalFileProvider(_testDirectory),
            WebRootFileProvider = new PhysicalFileProvider(webRoot)
        });
    }

    private static FormFile CreateFile(string fileName, string content)
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        return new FormFile(stream, 0, stream.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/pdf"
        };
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, recursive: true);
        }
    }

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "ResearchAtlas.Tests";
        public IFileProvider WebRootFileProvider { get; set; } = null!;
        public string WebRootPath { get; set; } = null!;
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = null!;
        public IFileProvider ContentRootFileProvider { get; set; } = null!;
    }
}
