using System.ComponentModel.DataAnnotations;

namespace PersonalResearchAssistantV5.Models;

public enum ReadingStatus { Unread, Reading, Reviewed }

public sealed class PaperPage
{
    public int PaperId { get; set; }
    public int Number { get; set; }
    public required string Text { get; set; }
    public UserPdf Paper { get; set; } = null!;
}

public sealed class PaperFile
{
    [Key] public int PaperId { get; set; }
    public required byte[] Content { get; set; }
}

public sealed class ResearchNote
{
    public int Id { get; set; }
    public int PaperId { get; set; }
    public int? Page { get; set; }
    [MaxLength(2000)] public required string Text { get; set; }
}

public sealed class PaperDetailsInput
{
    [StringLength(300)] public string? Title { get; set; }
    [StringLength(300)] public string? Authors { get; set; }
    [Range(1000, 2100)] public int? PublicationYear { get; set; }
    [StringLength(200)]
    [RegularExpression(@"10\.\d{4,9}/\S+", ErrorMessage = "Enter a DOI such as 10.1234/example, without the URL prefix.")]
    public string? Doi { get; set; }
    [StringLength(100)] public string? Collection { get; set; }
    [StringLength(250)] public string? Tags { get; set; }
    [EnumDataType(typeof(ReadingStatus))] public ReadingStatus ReadingStatus { get; set; }
}

public sealed record EvidenceHit(int PaperId, string Title, int Page, string Excerpt);
public sealed record EvidenceViewModel(string Query, string Collection, IReadOnlyList<string> Collections, IReadOnlyList<EvidenceHit> Hits);
