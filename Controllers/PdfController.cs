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
    private readonly ResearchLibrary _library;
    private readonly ILogger<PdfController> _logger;

    public PdfController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IPdfStorageService pdfStorage,
        ResearchLibrary library,
        ILogger<PdfController> logger)
    {
        _context = context;
        _userManager = userManager;
        _pdfStorage = pdfStorage;
        _library = library;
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

        try
        {
            var paper = await _library.AddAsync(file, userId, cancellationToken);
            return RedirectToAction(nameof(ExtractText), new { id = paper.Id });
        }
        catch (PdfUploadException exception)
        {
            TempData["Error"] = exception.Message;
            return RedirectToAction("UserHome", "Home");
        }

    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Download(int id)
    {
        var pdf = await GetAccessiblePdfAsync(id);
        if (pdf is null)
        {
            return NotFound();
        }

        if (pdf.StoredInDatabase)
        {
            var bytes = await _context.PaperFiles.Where(file => file.PaperId == id)
                .Select(file => file.Content).SingleOrDefaultAsync(HttpContext.RequestAborted);
            return bytes is null ? NotFound() : File(bytes, "application/pdf", pdf.FileName, enableRangeProcessing: true);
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
    public async Task<IActionResult> ExtractText(int id, int? page, CancellationToken token)
    {
        var pdf = await GetAccessiblePdfAsync(id);
        if (pdf is null)
        {
            return NotFound();
        }

        if (page.HasValue && (page.Value < 1 || page.Value > (pdf.PageCount ?? 0)))
            return NotFound();

        var pages = await _context.PaperPages.AsNoTracking().Where(item => item.PaperId == id)
            .OrderBy(item => item.Number).ToListAsync(token);
        var visiblePages = page.HasValue ? pages.Where(item => item.Number == page.Value).ToList() : pages;
        var owner = pdf.UserId == _userManager.GetUserId(User);
        return View("~/Views/Home/ExtractedText.cshtml", new ExtractTextViewModel
        {
            Paper = pdf,
            ExtractedText = string.Join("\n\n", visiblePages.Select(item => $"Page {item.Number}\n{item.Text}")),
            KeywordFrequency = PdfAnalysisService.ExtractKeywords(string.Join(" ", pages.Select(item => item.Text))),
            TextPages = pages.Select(item => item.Number).ToList(),
            SelectedPage = page,
            CanEdit = owner && User.IsInRole(AppRoles.User),
            IsAdminView = User.IsInRole(AppRoles.Admin),
            Notes = owner ? await _context.ResearchNotes.AsNoTracking().Where(note => note.PaperId == id)
                .OrderByDescending(note => note.Id).ToListAsync(token) : []
        });
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.User)]
    public async Task<IActionResult> IndexPaper(int id, CancellationToken token)
    {
        var userId = _userManager.GetUserId(User);
        var paper = await _context.UserPdfs.SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, token);
        if (paper is null)
            return NotFound();
        var path = _pdfStorage.ResolvePath(paper.FilePath);
        if (paper.PageCount is not null)
            return RedirectToAction(nameof(ExtractText), new { id });
        if (path is null)
            TempData["Error"] = "The original PDF could not be found. You can still edit its metadata or add notes.";
        else
        {
            try
            {
                await _library.IndexLegacyAsync(paper, path, token);
                TempData["Success"] = "The paper text is ready to search.";
            }
            catch (PdfUploadException error)
            {
                TempData["Error"] = error.Message;
            }
        }
        return RedirectToAction(nameof(ExtractText), new { id });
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

}
