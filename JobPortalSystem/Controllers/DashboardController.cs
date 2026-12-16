using JobPortalSystem.Data;
using JobPortalSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace JobPortalSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var model = new DashboardViewModel
            {
                DisplayName = user.Email ?? "User"
            };

            if (User.IsInRole("Employer"))
            {
                model.Role = "Employer";

                var company = await _context.CompanyProfiles
                    .FirstOrDefaultAsync(c => c.UserId == user.Id);

                if (company != null)
                {
                    model.DisplayName = company.CompanyName;

                    var myVacancies = await _context.Vacancies
                        .Where(v => v.CompanyProfileId == company.Id)
                        .ToListAsync();

                    var vacancyIds = myVacancies.Select(v => v.Id).ToList();

                    var applications = await _context.JobApplications
                        .Include(a => a.Vacancy)
                        .Where(a => vacancyIds.Contains(a.VacancyId))
                        .OrderByDescending(a => a.AppliedDate)
                        .ToListAsync();

                    model.TotalJobsPosted = myVacancies.Count;
                    model.ActiveJobsCount = myVacancies.Count(v => v.IsActive);
                    model.TotalApplicationsReceived = applications.Count;
                    model.ShortlistedCount = applications.Count(a => a.Status == "Shortlisted");
                    model.RecentApplications = applications.Take(5).ToList();
                }
            }
            else if (User.IsInRole("Applicant"))
            {
                model.Role = "Applicant";

                var myApps = await _context.JobApplications
                    .Include(a => a.Vacancy)
                        .ThenInclude(v => v!.CompanyProfile)
                    .Where(a => a.ApplicantId == user.Id)
                    .OrderByDescending(a => a.AppliedDate)
                    .ToListAsync();

                model.TotalAppliedJobs = myApps.Count;
                model.PendingApplicationsCount = myApps.Count(a => a.Status == "Submitted" || a.Status == "Reviewed");
                model.ApplicantShortlistedCount = myApps.Count(a => a.Status == "Shortlisted");

                // Jin applications ka status Employer ne update kiya hai unhein notification ke taur par dikhayein
                model.StatusNotifications = myApps
                    .Where(a => a.Status != "Submitted")
                    .ToList();
            }

            return View(model);
        }
    }
}