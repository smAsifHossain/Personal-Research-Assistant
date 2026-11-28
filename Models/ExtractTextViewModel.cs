using System.Collections.Generic;

namespace PersonalResearchAssistantV5.Models
{
    public class ExtractTextViewModel
    {
        public required UserPdf Paper { get; set; }
        public required string ExtractedText { get; set; }
        public required IReadOnlyDictionary<string, int> KeywordFrequency { get; set; }
        public required List<int> TextPages { get; set; }
        public required List<ResearchNote> Notes { get; set; }
        public int? SelectedPage { get; set; }
        public bool CanEdit { get; set; }
        public bool IsAdminView { get; set; }
    }
}
