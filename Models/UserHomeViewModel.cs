using System.Collections.Generic;

namespace PersonalResearchAssistantV5.Models
{
    public class UserHomeViewModel
    {
        public required ApplicationUser User { get; set; }
        public required List<UserPdf> UploadedPdfs { get; set; }
        public required IReadOnlyList<string> Collections { get; set; }
        public required string Query { get; set; }
        public required string Collection { get; set; }
        public ReadingStatus? Status { get; set; }
        public required int Total { get; set; }
        public required int Reading { get; set; }
        public required int Reviewed { get; set; }
    }
}
