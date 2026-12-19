using System.Security.Claims;
using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Controllers
{
    // Zarządzanie kontami użytkowników – tylko dla administratora
    [Authorize(Roles = "admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public UsersController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Users
        public async Task<IActionResult> Index(string? Fraza)
        {
            var users = _context.Users
                .Include(u => u.Events)
                .AsQueryable();

            if (!string.IsNullOrEmpty(Fraza))
            {
                users = users.Where(u => u.FirstName!.Contains(Fraza) || u.LastName!.Contains(Fraza) || u.Email!.Contains(Fraza));
            }

            // lista identyfikatorów administratorów – do oznaczenia ich na liście
            var admins = await _userManager.GetUsersInRoleAsync("admin");
            ViewData["AdminIds"] = admins.Select(a => a.Id).ToList();
            ViewData["Fraza"] = Fraza;

            return View(await users.OrderBy(u => u.LastName).ToListAsync());
        }

        // GET: Users/Details/id
        // Dane użytkownika i jego zgłoszenia
        public async Task<IActionResult> Details(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Events)
                .ThenInclude(e => e.Category)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            ViewData["IsAdmin"] = await _userManager.IsInRoleAsync(user, "admin");
            ViewData["IsLocked"] = await _userManager.IsLockedOutAsync(user);
            ViewData["IsCurrentUser"] = user.Id == User.FindFirstValue(ClaimTypes.NameIdentifier);

            return View(user);
        }

        // POST: Users/Lock/id
        // Blokuje albo odblokowuje konto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (user.Id == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "Nie możesz zablokować własnego konta.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                TempData["Success"] = "Konto zostało odblokowane.";
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.Now.AddYears(100));
                TempData["Success"] = "Konto zostało zablokowane.";
            }

            // zmiana „stempla bezpieczeństwa” wylogowuje użytkownika na wszystkich urządzeniach
            await _userManager.UpdateSecurityStampAsync(user);
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Users/ChangeRole/id
        // Nadaje albo odbiera rolę administratora
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (user.Id == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "Nie możesz zmienić własnych uprawnień.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (await _userManager.IsInRoleAsync(user, "admin"))
            {
                await _userManager.RemoveFromRoleAsync(user, "admin");
                TempData["Success"] = user.FullName + " nie jest już administratorem.";
            }
            else
            {
                await _userManager.AddToRoleAsync(user, "admin");
                TempData["Success"] = user.FullName + " otrzymał(a) uprawnienia administratora.";
            }

            await _userManager.UpdateSecurityStampAsync(user);
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
