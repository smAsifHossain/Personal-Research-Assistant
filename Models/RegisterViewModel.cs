using System.ComponentModel.DataAnnotations;

namespace PersonalResearchAssistantV5.Models
{
    public class RegisterViewModel
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public required string Name { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Contact Number")]
        public required string ContactNumber { get; set; }

        [Required, StringLength(160)]
        [EmailAddress]
        public required string Email { get; set; }

        [Required, StringLength(100, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
        [Display(Name = "Confirm password")]
        public required string ConfirmPassword { get; set; }
    }
}
