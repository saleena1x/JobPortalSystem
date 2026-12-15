using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace JobPortalSystem.Models
{
    public class CompanyProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [Required(ErrorMessage = "Company ka naam zaroori hai")]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        public string? Industry { get; set; }
        public string? Location { get; set; }
        public string? Website { get; set; }
        public string? Description { get; set; }
    }
}