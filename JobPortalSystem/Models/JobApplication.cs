using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace JobPortalSystem.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        public int VacancyId { get; set; }
        public Vacancy? Vacancy { get; set; }

        [Required]
        public string ApplicantId { get; set; } = string.Empty;
        public IdentityUser? Applicant { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string CvFilePath { get; set; } = string.Empty;

        public string? CoverLetter { get; set; }

        // Status: Submitted, Under Review, Shortlisted, Interview, Rejected, Hired
        public string Status { get; set; } = "Submitted";

        public DateTime AppliedDate { get; set; } = DateTime.Now;
    }
}