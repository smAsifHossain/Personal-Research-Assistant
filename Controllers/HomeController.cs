using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalResearchAssistantV5.Data;
using PersonalResearchAssistantV5.Models;
using PersonalResearchAssistantV5.Services;
using System.Diagnostics;

namespace PersonalResearchAssistantV5.Controllers;

[Authorize]
public sealed class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IPdfStorageService _pdfStorage;

    public HomeController(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        IPdfStorageService pdfStorage)
    {
        _userManager = userManager;
        _context = context;
        _pdfStorage = pdfStorage;
    }

    [AllowAnonymous]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return User.IsInRole(AppRoles.Admin)
                ? RedirectToAction(nameof(AdminHome))
                : RedirectToAction(nameof(UserHome));
        }

        return View();
    }

    [AllowAnonymous]
    public IActionResult Privacy() => View();

    [Authorize(Roles = AppRoles.User)]
    public async Task<IActionResult> UserHome(string? q, string? collection, ReadingStatus? status, CancellationToken token)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var papers = _context.UserPdfs
            .AsNoTracking()
            .Where(pdf => pdf.UserId == user.Id);
        var counts = await papers.GroupBy(paper => paper.ReadingStatus)
            .Select(group => new { Status = group.Key, Count = group.Count() }).ToListAsync(token);
        var collections = await papers.Where(paper => paper.Collection != null)
            .Select(paper => paper.Collection!).Distinct().OrderBy(name => name).ToListAsync(token);
        var query = ResearchLibrary.NormalizeSearchText(q ?? "");
        query = query[..Math.Min(query.Length, 100)];
        collection ??= "";
        var filtered = papers;
        if (collection.Length > 0)
            filtered = filtered.Where(paper => paper.Collection == collection);
        if (status.HasValue && Enum.IsDefined(status.Value))
            filtered = filtered.Where(paper => paper.ReadingStatus == status);
        if (query.Length > 0)
        {
            var term = query.ToLowerInvariant();
            filtered = filtered.Where(paper => paper.FileName.ToLower().Contains(term)
                || (paper.Title ?? "").ToLower().Contains(term)
                || (paper.Authors ?? "").ToLower().Contains(term)
                || (paper.Tags ?? "").ToLower().Contains(term)
                || (paper.Doi ?? "").ToLower().Contains(term)
                || paper.Notes.Any(note => note.Text.ToLower().Contains(term)));
        }

        return View(new UserHomeViewModel
        {
            User = user,
            UploadedPdfs = await filtered.OrderByDescending(paper => paper.Id).ToListAsync(token),
            Query = query,
            Collection = collection,
            Collections = collections,
            Status = status,
            Total = counts.Sum(item => item.Count),
            Reading = counts.SingleOrDefault(item => item.Status == ReadingStatus.Reading)?.Count ?? 0,
            Reviewed = counts.SingleOrDefault(item => item.Status == ReadingStatus.Reviewed)?.Count ?? 0
        });
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> AdminHome()
    {
        var allUsers = await _userManager.Users
            .AsNoTracking()
            .OrderBy(user => user.Name)
            .ToListAsync();
        var pendingUsers = new List<ApplicationUser>();
        var approvedUsers = new List<ApplicationUser>();

        foreach (var user in allUsers)
        {
            var roles = await _userManager.GetRolesAsync(user);
            (roles.Count == 0 ? pendingUsers : approvedUsers).Add(user);
        }

        var uploadedPdfs = await _context.UserPdfs
            .AsNoTracking()
            .Include(pdf => pdf.User)
            .OrderByDescending(pdf => pdf.Id)
            .ToListAsync();

        return View(new AdminHomeViewModel
        {
            PendingUsers = pendingUsers,
            ApprovedUsers = approvedUsers,
            UploadedPdfs = uploadedPdfs
        });
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> ApproveUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            TempData["Error"] = "That account could not be found.";
            return RedirectToAction(nameof(AdminHome));
        }

        var existingRoles = await _userManager.GetRolesAsync(user);
        if (existingRoles.Count > 0)
        {
            TempData["Info"] = $"{user.Name} is already approved.";
            return RedirectToAction(nameof(AdminHome));
        }

        user.UserType = AppRoles.User;
        await _userManager.UpdateAsync(user);
        var result = await _userManager.AddToRoleAsync(user, AppRoles.User);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"{user.Name} can now access the workspace."
            : "The account could not be approved.";

        return RedirectToAction(nameof(AdminHome));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeclineUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            TempData["Error"] = "That account could not be found.";
            return RedirectToAction(nameof(AdminHome));
        }

        if ((await _userManager.GetRolesAsync(user)).Count > 0)
        {
            TempData["Error"] = "Only pending account requests can be declined.";
            return RedirectToAction(nameof(AdminHome));
        }

        var result = await _userManager.DeleteAsync(user);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "The account request was declined."
            : "The account request could not be declined.";
        return RedirectToAction(nameof(AdminHome));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteUser(string userId)
    {
        var currentUserId = _userManager.GetUserId(User);
        if (string.Equals(currentUserId, userId, StringComparison.Ordinal))
        {
            TempData["Error"] = "You cannot delete your own administrator account.";
            return RedirectToAction(nameof(AdminHome));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            TempData["Error"] = "That account could not be found.";
            return RedirectToAction(nameof(AdminHome));
        }

        var files = await _context.UserPdfs
            .Where(pdf => pdf.UserId == userId)
            .Select(pdf => pdf.FilePath)
            .ToListAsync();
        var result = await _userManager.DeleteAsync(user);

        if (result.Succeeded)
        {
            foreach (var file in files)
            {
                _pdfStorage.Delete(file);
            }
        }

        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"{user.Name}'s account and library were removed."
            : "The account could not be deleted.";
        return RedirectToAction(nameof(AdminHome));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
