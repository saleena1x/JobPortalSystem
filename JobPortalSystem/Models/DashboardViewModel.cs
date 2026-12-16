using System.Collections.Generic;

namespace JobPortalSystem.Models
{
    public class DashboardViewModel
    {
        public string Role { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;

        // Employer Stats
        public int TotalJobsPosted { get; set; }
        public int ActiveJobsCount { get; set; }
        public int TotalApplicationsReceived { get; set; }
        public int ShortlistedCount { get; set; }
        public List<JobApplication> RecentApplications { get; set; } = new();

        // Applicant Stats & Notifications
        public int TotalAppliedJobs { get; set; }
        public int PendingApplicationsCount { get; set; }
        public int ApplicantShortlistedCount { get; set; }
        public List<JobApplication> StatusNotifications { get; set; } = new();
    }
}