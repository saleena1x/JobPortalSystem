using JobPortalSystem.Data;
using JobPortalSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    [Authorize]
    public class JobApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public JobApplicationsController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // GET: JobApplications/Apply/5 (Applicant ke liye Apply + CV Upload form)
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Apply(int? vacancyId)
        {
            if (vacancyId == null) return NotFound();

            var vacancy = await _context.Vacancies
                .Include(v => v.CompanyProfile)
                .FirstOrDefaultAsync(v => v.Id == vacancyId && v.IsActive);

            if (vacancy == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            bool alreadyApplied = await _context.JobApplications
                .AnyAsync(a => a.VacancyId == vacancyId && a.ApplicantId == userId);

            if (alreadyApplied)
            {
                TempData["WarningMessage"] = "Aap is job ke liye pehle hi apply kar chuke hain.";
                return RedirectToAction(nameof(MyApplications));
            }

            ViewBag.Vacancy = vacancy;
            return View(new JobApplication { VacancyId = vacancy.Id });
        }

        // POST: JobApplications/Apply (CV file upload aur application database mein save)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Apply(JobApplication model, IFormFile? cvFile)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var vacancy = await _context.Vacancies
                .Include(v => v.CompanyProfile)
                .FirstOrDefaultAsync(v => v.Id == model.VacancyId);

            if (vacancy == null) return NotFound();

            // CV File validation
            if (cvFile == null || cvFile.Length == 0)
            {
                ModelState.AddModelError("CvFilePath", "Apni CV (PDF ya DOCX) upload karna zaroori hai.");
            }
            else
            {
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                var ext = Path.GetExtension(cvFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("CvFilePath", "Sirf PDF, DOC, ya DOCX file upload karein.");
                }
            }

            model.ApplicantId = userId;
            model.AppliedDate = DateTime.Now;
            model.Status = "Submitted";
            ModelState.Remove("ApplicantId");
            ModelState.Remove("CvFilePath");

            if (ModelState.IsValid && cvFile != null)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "cvs");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(cvFile.FileName)}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await cvFile.CopyToAsync(stream);
                }

                model.CvFilePath = "/uploads/cvs/" + uniqueFileName;

                _context.JobApplications.Add(model);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Aapki application aur CV kamyabi se submit ho gayi hai!";
                return RedirectToAction(nameof(MyApplications));
            }

            ViewBag.Vacancy = vacancy;
            return View(model);
        }

        // GET: JobApplications/MyApplications (Applicant apni submitted applications dekhe)
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> MyApplications()
        {
            var userId = _userManager.GetUserId(User);
            var applications = await _context.JobApplications
                .Include(a => a.Vacancy)
                    .ThenInclude(v => v!.CompanyProfile)
                .Where(a => a.ApplicantId == userId)
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            return View(applications);
        }

        // GET: JobApplications/ManageApplications?vacancyId=5 (Employer kisi job par aayi applications dekhe)
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> ManageApplications(int vacancyId)
        {
            var userId = _userManager.GetUserId(User);
            var vacancy = await _context.Vacancies
                .Include(v => v.CompanyProfile)
                .FirstOrDefaultAsync(v => v.Id == vacancyId && v.CompanyProfile!.UserId == userId);

            if (vacancy == null) return NotFound();

            var applications = await _context.JobApplications
                .Include(a => a.Applicant)
                .Where(a => a.VacancyId == vacancyId)
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            ViewBag.VacancyTitle = vacancy.Title;
            return View(applications);
        }

        // POST: JobApplications/UpdateStatus (Employer candidate ka status update kare)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var userId = _userManager.GetUserId(User);
            var application = await _context.JobApplications
                .Include(a => a.Vacancy)
                    .ThenInclude(v => v!.CompanyProfile)
                .FirstOrDefaultAsync(a => a.Id == id && a.Vacancy!.CompanyProfile!.UserId == userId);

            if (application == null) return NotFound();

            application.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Candidate ka status '{status}' kar diya gaya hai.";
            return RedirectToAction(nameof(ManageApplications), new { vacancyId = application.VacancyId });
        }
    }
}