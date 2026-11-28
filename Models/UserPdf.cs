using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalResearchAssistantV5.Models
{
    public class UserPdf
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string FileName { get; set; }

        [Required]
        public required string FilePath { get; set; }

        [Required]
        public required string UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [MaxLength(300)] public string? Title { get; set; }
        [MaxLength(300)] public string? Authors { get; set; }
        [MaxLength(200)] public string? Doi { get; set; }
        [MaxLength(100)] public string? Collection { get; set; }
        [MaxLength(250)] public string? Tags { get; set; }
        [MaxLength(64)] public string? Sha256 { get; set; }
        public int? PublicationYear { get; set; }
        public ReadingStatus ReadingStatus { get; set; }
        public int? PageCount { get; set; }
        public bool IndexIsPartial { get; set; }
        public bool StoredInDatabase { get; set; }
        public long StorageBytes { get; set; }
        public List<PaperPage> Pages { get; set; } = [];
        public List<ResearchNote> Notes { get; set; } = [];

        public string DisplayTitle => Title ?? FileName;
    }
}
