using System.ComponentModel.DataAnnotations;

namespace JobPortalSystem.Models
{
    public class Vacancy
    {
        public int Id { get; set; }

        [Required]
        public int CompanyProfileId { get; set; }
        public CompanyProfile? CompanyProfile { get; set; }

        [Required(ErrorMessage = "Job title likhna zaroori hai")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public string? SalaryRange { get; set; }

        [Required]
        [Display(Name = "Job Type")]
        public string JobType { get; set; } = "Full-Time"; // Full-Time, Part-Time, Remote

        public bool IsActive { get; set; } = true;

        public DateTime PostedDate { get; set; } = DateTime.Now;
    }
}