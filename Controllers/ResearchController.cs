using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalResearchAssistantV5.Data;
using PersonalResearchAssistantV5.Models;
using PersonalResearchAssistantV5.Services;

namespace PersonalResearchAssistantV5.Controllers;

[Authorize(Roles = AppRoles.User)]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class ResearchController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    private IQueryable<UserPdf> MyPapers()
    {
        var owner = users.GetUserId(User);
        return db.UserPdfs.Where(paper => paper.UserId == owner);
    }

    [HttpGet]
    public async Task<IActionResult> Evidence(string? q, string? collection, CancellationToken token)
    {
        var ownPapers = MyPapers().AsNoTracking();
        var collections = await ownPapers.Where(paper => paper.Collection != null)
            .Select(paper => paper.Collection!).Distinct().OrderBy(name => name).ToListAsync(token);
        var query = ResearchLibrary.NormalizeSearchText(q ?? "");
        query = query[..Math.Min(query.Length, 100)];
        var hits = new List<EvidenceHit>();
        if (query.Length >= 2)
        {
            if (!string.IsNullOrEmpty(collection))
                ownPapers = ownPapers.Where(paper => paper.Collection == collection);

            var term = query.ToLowerInvariant();
            var pages = await ownPapers.SelectMany(paper => paper.Pages)
                .Where(page => page.Text.ToLower().Contains(term))
                .OrderByDescending(page => page.PaperId).ThenBy(page => page.Number)
                .Select(page => new { page.PaperId, page.Paper.Title, page.Paper.FileName, page.Number, page.Text })
                .Take(30).ToListAsync(token);
            hits.AddRange(pages.Select(page => new EvidenceHit(page.PaperId, page.Title ?? page.FileName,
                page.Number, ResearchLibrary.Excerpt(page.Text, query))));
        }

        return View(new EvidenceViewModel(query, collection ?? "", collections, hits));
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, PaperDetailsInput input, CancellationToken token)
    {
        var paper = await MyPapers().SingleOrDefaultAsync(item => item.Id == id, token);
        if (paper is null)
            return NotFound();
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(value => value.Errors)
                .Select(error => error.ErrorMessage).FirstOrDefault(message => message.Length > 0) ?? "Check the paper details and try again.";
            return OpenPaper(id);
        }
        paper.Title = Clean(input.Title);
        paper.Authors = Clean(input.Authors);
        paper.PublicationYear = input.PublicationYear;
        paper.Doi = Clean(input.Doi);
        paper.Collection = Clean(input.Collection);
        paper.Tags = Clean(input.Tags);
        paper.ReadingStatus = input.ReadingStatus;
        await db.SaveChangesAsync(token);
        TempData["Success"] = "Paper details saved.";
        return OpenPaper(id);
    }

    [HttpPost]
    public async Task<IActionResult> AddNote(int id, int? page, string? text, CancellationToken token)
    {
        var paper = await MyPapers().AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, token);
        if (paper is null)
            return NotFound();
        text = text?.Trim().Replace("\0", "");
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(text) || text.Length > 2000 ||
            (page.HasValue && (page < 1 || page > (paper.PageCount ?? 0))))
        {
            TempData["Error"] = "Enter a note of up to 2,000 characters and a valid PDF page, or leave the page blank.";
            return OpenPaper(id);
        }
        if (await db.ResearchNotes.CountAsync(note => note.PaperId == id, token) >= 50)
        {
            TempData["Error"] = "This paper already has 50 notes. Export or remove an existing note to add another.";
            return OpenPaper(id, page);
        }
        db.ResearchNotes.Add(new ResearchNote { PaperId = id, Page = page, Text = text });
        await db.SaveChangesAsync(token);
        TempData["Success"] = "Research note saved.";
        return OpenPaper(id, page);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteNote(int id, int noteId, CancellationToken token)
    {
        var owned = MyPapers();
        var removed = await db.ResearchNotes.Where(note => note.Id == noteId && note.PaperId == id &&
            owned.Any(paper => paper.Id == note.PaperId)).ExecuteDeleteAsync(token);
        return removed == 0 ? NotFound() : OpenPaper(id);
    }

    [HttpGet]
    public async Task<IActionResult> Citation(int id, CancellationToken token)
    {
        var paper = await MyPapers().AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, token);
        if (paper is null)
            return NotFound();
        var fields = new List<string> { $"  title = {{{BibText(paper.DisplayTitle)}}}" };
        if (paper.Authors is not null)
            fields.Add($"  author = {{{BibText(paper.Authors)}}}");
        if (paper.PublicationYear is int year)
            fields.Add($"  year = {{{year}}}");
        if (paper.Doi is not null)
            fields.Add($"  doi = {{{BibText(paper.Doi)}}}");
        return TextFile($"@misc{{atlas{paper.Id},\n{string.Join(",\n", fields)}\n}}\n", $"paper-{id}.bib");
    }

    [HttpGet]
    public async Task<IActionResult> Notebook(string? collection, CancellationToken token)
    {
        var papers = MyPapers().AsNoTracking().Where(paper => paper.Notes.Any());
        if (!string.IsNullOrEmpty(collection))
            papers = papers.Where(paper => paper.Collection == collection);
        var entries = await papers.Include(paper => paper.Notes).OrderBy(paper => paper.Title).ThenBy(paper => paper.Id)
            .ToListAsync(token);
        var notebook = new StringBuilder("# Research notebook\n");
        foreach (var paper in entries)
        {
            notebook.Append($"\n## {MarkdownLine(paper.DisplayTitle)}\n");
            var source = string.Join(" · ", new[] { paper.Authors, paper.PublicationYear?.ToString(), paper.Doi }
                .Where(value => !string.IsNullOrWhiteSpace(value)));
            if (source.Length > 0)
                notebook.AppendLine(MarkdownLine(source));
            foreach (var note in paper.Notes.OrderBy(note => note.Page).ThenBy(note => note.Id))
            {
                var label = note.Page is int page ? $"PDF page {page}" : "General note";
                notebook.Append($"\n**{label}**\n");
                foreach (var line in note.Text.Replace("\r", "").Split('\n'))
                    notebook.AppendLine($"> {MarkdownLine(line)}");
            }
        }
        if (entries.Count == 0)
            notebook.AppendLine("\nNo notes saved for this selection.");
        return TextFile(notebook.ToString(), "research-notebook.md");
    }

    private IActionResult OpenPaper(int id, int? page = null) =>
        RedirectToAction("ExtractText", "Pdf", new { id, page });

    private FileContentResult TextFile(string content, string name) => File(Encoding.UTF8.GetBytes(content), "text/plain; charset=utf-8", name);

    private static string? Clean(string? value)
    {
        var cleaned = value?.Replace("\0", "").Trim();
        return string.IsNullOrWhiteSpace(cleaned) ? null : cleaned;
    }

    private static string MarkdownLine(string value) =>
        ResearchLibrary.NormalizeSearchText(value).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    private static string BibText(string value) => string.Concat(ResearchLibrary.NormalizeSearchText(value).Select(character => character switch
    {
        '\\' => @"\textbackslash{}",
        '~' => @"\textasciitilde{}",
        '^' => @"\textasciicircum{}",
        '&' or '%' or '$' or '#' or '_' or '{' or '}' => $"\\{character}",
        _ => character.ToString()
    }));
}
