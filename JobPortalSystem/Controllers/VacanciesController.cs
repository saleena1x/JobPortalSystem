using JobPortalSystem.Data;
using JobPortalSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    public class VacanciesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VacanciesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Vacancies (Browse Jobs with Search & Filters)
        public async Task<IActionResult> Index(string? searchTitle, string? searchLocation, string? jobType)
        {
            var query = _context.Vacancies
                .Include(v => v.CompanyProfile)
                .Where(v => v.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTitle))
            {
                query = query.Where(v => v.Title.Contains(searchTitle) ||
                                         (v.CompanyProfile != null && v.CompanyProfile.CompanyName.Contains(searchTitle)));
            }

            if (!string.IsNullOrWhiteSpace(searchLocation))
            {
                query = query.Where(v => v.Location.Contains(searchLocation));
            }

            if (!string.IsNullOrWhiteSpace(jobType))
            {
                query = query.Where(v => v.JobType == jobType);
            }

            ViewBag.SearchTitle = searchTitle;
            ViewBag.SearchLocation = searchLocation;
            ViewBag.JobType = jobType;

            var vacancies = await query
                .OrderByDescending(v => v.PostedDate)
                .ToListAsync();

            return View(vacancies);
        }

        // GET: Vacancies/MyJobs (Sirf Employer apni post ki hui jobs dekhe)
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> MyJobs()
        {
            var userId = _userManager.GetUserId(User);
            var company = await _context.CompanyProfiles.FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
            {
                TempData["WarningMessage"] = "Job post karne se pehle apni Company Profile mukammal karein.";
                return RedirectToAction("Index", "CompanyProfiles");
            }

            var myVacancies = await _context.Vacancies
                .Where(v => v.CompanyProfileId == company.Id)
                .OrderByDescending(v => v.PostedDate)
                .ToListAsync();

            return View(myVacancies);
        }

        // GET: Vacancies/Create (Nayi job post karne ka form)
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            var company = await _context.CompanyProfiles.FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
            {
                TempData["WarningMessage"] = "Job post karne se pehle apni Company Profile banayein.";
                return RedirectToAction("Index", "CompanyProfiles");
            }

            return View(new Vacancy());
        }

        // POST: Vacancies/Create (Nayi job database mein save kare)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create(Vacancy model)
        {
            var userId = _userManager.GetUserId(User);
            var company = await _context.CompanyProfiles.FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
            {
                return RedirectToAction("Index", "CompanyProfiles");
            }

            model.CompanyProfileId = company.Id;
            model.PostedDate = DateTime.Now;
            model.IsActive = true;
            ModelState.Remove("CompanyProfileId");

            if (ModelState.IsValid)
            {
                _context.Vacancies.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Nayi job kamyabi se post ho gayi hai!";
                return RedirectToAction(nameof(MyJobs));
            }

            return View(model);
        }

        // GET: Vacancies/Details/5 (Job ki mukammal tafseel)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vacancy = await _context.Vacancies
                .Include(v => v.CompanyProfile)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vacancy == null) return NotFound();

            return View(vacancy);
        }
    }
}