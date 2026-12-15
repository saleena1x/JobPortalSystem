using JobPortalSystem.Data;
using JobPortalSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    [Authorize(Roles = "Employer")]
    public class CompanyProfilesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CompanyProfilesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: CompanyProfiles/Index (Employer apni profile dekhe ya edit kare)
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var profile = await _context.CompanyProfiles
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (profile == null)
            {
                profile = new CompanyProfile { UserId = userId };
            }

            return View(profile);
        }

        // POST: CompanyProfiles/Index (Profile save ya update kare)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CompanyProfile model)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            model.UserId = userId;
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var existingProfile = await _context.CompanyProfiles
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (existingProfile == null)
                {
                    _context.CompanyProfiles.Add(model);
                }
                else
                {
                    existingProfile.CompanyName = model.CompanyName;
                    existingProfile.Industry = model.Industry;
                    existingProfile.Location = model.Location;
                    existingProfile.Website = model.Website;
                    existingProfile.Description = model.Description;
                    _context.CompanyProfiles.Update(existingProfile);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Company profile kamyabi se save ho gayi hai!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
    }
}