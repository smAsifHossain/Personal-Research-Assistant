using iText.Kernel.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalResearchAssistantV5.Data;
using PersonalResearchAssistantV5.Models;
using PersonalResearchAssistantV5.Services;

namespace PersonalResearchAssistantV5.Controllers;

[Authorize]
public sealed class PdfController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPdfStorageService _pdfStorage;
    private readonly IPdfAnalysisService _pdfAnalysis;
    private readonly ILogger<PdfController> _logger;

    public PdfController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IPdfStorageService pdfStorage,
        IPdfAnalysisService pdfAnalysis,
        ILogger<PdfController> logger)
    {
        _context = context;
        _userManager = userManager;
        _pdfStorage = pdfStorage;
        _pdfAnalysis = pdfAnalysis;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.User)]
    [RequestSizeLimit(PdfStorageService.MaxFileSizeBytes + 1024 * 1024)]
    public async Task<IActionResult> UploadPdf(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            TempData["Error"] = "Choose a PDF to upload.";
            return RedirectToAction("UserHome", "Home");
        }

        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        PdfUploadResult upload;
        try
        {
            upload = await _pdfStorage.SaveAsync(file, cancellationToken);
        }
        catch (PdfUploadException exception)
        {
            TempData["Error"] = exception.Message;
            return RedirectToAction("UserHome", "Home");
        }

        var newPdf = new UserPdf
        {
            UserId = userId,
            FileName = upload.OriginalFileName,
            FilePath = upload.StoredFileName
        };

        try
        {
            _context.UserPdfs.Add(newPdf);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            _pdfStorage.Delete(upload.StoredFileName);
            throw;
        }

        TempData["Success"] = $"{upload.OriginalFileName} was added to your library.";
        return RedirectToAction("UserHome", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var pdf = await GetAccessiblePdfAsync(id);
        if (pdf is null)
        {
            return NotFound();
        }

        var path = _pdfStorage.ResolvePath(pdf.FilePath);
        if (path is null)
        {
            return NotFound();
        }

        return PhysicalFile(path, "application/pdf", pdf.FileName, enableRangeProcessing: true);
    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> ExtractText(int id)
    {
        var pdf = await GetAccessiblePdfAsync(id);
        if (pdf is null)
        {
            return NotFound();
        }

        var path = _pdfStorage.ResolvePath(pdf.FilePath);
        if (path is null)
        {
            TempData["Error"] = "The stored PDF could not be found.";
            return RedirectToDashboard();
        }

        try
        {
            var analysis = _pdfAnalysis.Analyze(path);
            return View("~/Views/Home/ExtractedText.cshtml", new ExtractTextViewModel
            {
                FileName = pdf.FileName,
                ExtractedText = analysis.Text,
                Title = analysis.Title,
                Author = analysis.Author,
                PublicationDate = analysis.PublicationDate,
                KeywordFrequency = analysis.Keywords,
                PageCount = analysis.PageCount,
                WasTruncated = analysis.WasTruncated,
                IsAdminView = User.IsInRole(AppRoles.Admin)
            });
        }
        catch (Exception exception) when (exception is PdfException or IOException)
        {
            _logger.LogWarning(exception, "Could not analyze PDF {PdfId}", id);
            TempData["Error"] = "This PDF could not be read. It may be encrypted or damaged.";
            return RedirectToDashboard();
        }
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.User)]
    public async Task<IActionResult> DeletePdf(int id)
    {
        var userId = _userManager.GetUserId(User);
        var pdf = await _context.UserPdfs.FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (pdf is null)
        {
            return NotFound();
        }

        await DeletePdfAsync(pdf);
        TempData["Success"] = $"{pdf.FileName} was removed.";
        return RedirectToAction("UserHome", "Home");
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> AdminDeletePdf(int id)
    {
        var pdf = await _context.UserPdfs.FindAsync(id);
        if (pdf is null)
        {
            return NotFound();
        }

        await DeletePdfAsync(pdf);
        TempData["Success"] = $"{pdf.FileName} was removed from the workspace.";
        return RedirectToAction("AdminHome", "Home");
    }

    private async Task<UserPdf?> GetAccessiblePdfAsync(int id)
    {
        var pdf = await _context.UserPdfs.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (pdf is null)
        {
            return null;
        }

        return User.IsInRole(AppRoles.Admin) || pdf.UserId == _userManager.GetUserId(User)
            ? pdf
            : null;
    }

    private async Task DeletePdfAsync(UserPdf pdf)
    {
        _context.UserPdfs.Remove(pdf);
        await _context.SaveChangesAsync();

        try
        {
            _pdfStorage.Delete(pdf.FilePath);
        }
        catch (IOException exception)
        {
            _logger.LogWarning(exception, "Database record {PdfId} was removed, but its file could not be deleted.", pdf.Id);
        }
    }

    private IActionResult RedirectToDashboard() => User.IsInRole(AppRoles.Admin)
        ? RedirectToAction("AdminHome", "Home")
        : RedirectToAction("UserHome", "Home");
}
