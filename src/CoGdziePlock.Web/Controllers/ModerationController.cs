using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Infrastructure;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Controllers
{
    // Moderacja zgłoszonych wydarzeń – tylko dla administratora
    [Authorize(Roles = "admin")]
    public class ModerationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ModerationController(ApplicationDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        // GET: Moderation?status=Pending
        // Lista zgłoszeń – domyślnie oczekujące, od najstarszego
        public async Task<IActionResult> Index(EventStatus? status, bool wszystkie = false, string? Fraza = null)
        {
            if (status == null && !wszystkie)
            {
                status = EventStatus.Pending;
            }

            var events = _context.Events
                .Include(e => e.Category)
                .Include(e => e.Author)
                .AsQueryable();

            if (status != null)
            {
                events = events.Where(e => e.Status == status);
            }

            if (!string.IsNullOrEmpty(Fraza))
            {
                events = events.Where(e => e.Title.Contains(Fraza) || e.Location.Contains(Fraza));
            }

            if (status == EventStatus.Pending)
            {
                events = events.OrderBy(e => e.AddedDate);
            }
            else
            {
                events = events.OrderByDescending(e => e.AddedDate);
            }

            ViewData["Status"] = status;
            ViewData["Fraza"] = Fraza;
            return View(await events.ToListAsync());
        }

        // GET: Moderation/Review/5
        // Ekran moderacji pojedynczego zgłoszenia
        public async Task<IActionResult> Review(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ev = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Author)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (ev == null)
            {
                return NotFound();
            }

            return View(ev);
        }

        // POST: Moderation/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            ev.Status = EventStatus.Approved;
            ev.ModerationNote = null;
            ev.ReviewedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Wydarzenie zostało opublikowane na stronie.";
            return GoToNextPending(id);
        }

        // POST: Moderation/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? reason)
        {
            var ev = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Author)
                .FirstOrDefaultAsync(e => e.EventId == id);
            if (ev == null)
            {
                return NotFound();
            }

            // powód odrzucenia jest obowiązkowy – autor zobaczy go w swoim panelu
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 10)
            {
                ModelState.AddModelError("reason", "Podaj powód odrzucenia (co najmniej 10 znaków).");
                ViewData["ShowRejectForm"] = true;
                return View("Review", ev);
            }

            ev.Status = EventStatus.Rejected;
            ev.IsFeatured = false;
            ev.ModerationNote = reason.Trim();
            ev.ReviewedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Zgłoszenie zostało odrzucone. Autor zobaczy powód w swoim panelu.";
            return GoToNextPending(id);
        }

        // POST: Moderation/Feature/5
        // Wyróżnienie wydarzenia na stronie głównej (lub usunięcie wyróżnienia)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Feature(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            if (ev.Status == EventStatus.Approved)
            {
                ev.IsFeatured = !ev.IsFeatured;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Review), new { id });
        }

        // GET: Moderation/Edit/5
        // Administrator może poprawić treść zgłoszenia (np. literówki) – status się nie zmienia
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            ViewData["Kategorie"] = await _context.Categories.OrderBy(c => c.SortOrder).ToListAsync();
            return View(ev);
        }

        // POST: Moderation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Title,Description,StartDate,EndDate,Location,TicketType,Price,WebsiteUrl,PosterAlt,CategoryId")] Event formData)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            if (formData.TicketType == TicketType.Paid && formData.Price == null)
            {
                ModelState.AddModelError("Price", "Dla wydarzenia płatnego podaj cenę biletu.");
            }
            if (formData.TicketType != TicketType.Paid)
            {
                formData.Price = null;
                ModelState.Remove("Price");
            }

            if (!ModelState.IsValid)
            {
                formData.EventId = id;
                formData.Poster = ev.Poster;
                ViewData["Kategorie"] = await _context.Categories.OrderBy(c => c.SortOrder).ToListAsync();
                return View(formData);
            }

            ev.Title = formData.Title;
            ev.Description = formData.Description;
            ev.StartDate = formData.StartDate;
            ev.EndDate = formData.EndDate;
            ev.Location = formData.Location;
            ev.TicketType = formData.TicketType;
            ev.Price = formData.Price;
            ev.WebsiteUrl = formData.WebsiteUrl;
            ev.PosterAlt = formData.PosterAlt;
            ev.CategoryId = formData.CategoryId;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Zmiany w zgłoszeniu zostały zapisane.";
            return RedirectToAction(nameof(Review), new { id });
        }

        // POST: Moderation/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            new ImageFileUpload(_hostingEnvironment).DeleteFile(ev.Poster, "posters");
            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Wydarzenie zostało usunięte.";
            return RedirectToAction(nameof(Index), new { wszystkie = true });
        }

        // Po decyzji przechodzimy od razu do kolejnego oczekującego zgłoszenia
        private IActionResult GoToNextPending(int currentId)
        {
            var next = _context.Events
                .Where(e => e.Status == EventStatus.Pending && e.EventId != currentId)
                .OrderBy(e => e.AddedDate)
                .FirstOrDefault();

            if (next != null)
            {
                return RedirectToAction(nameof(Review), new { id = next.EventId });
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
