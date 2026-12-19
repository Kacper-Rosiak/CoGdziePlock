using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Controllers
{
    // Pulpit administratora z najważniejszymi wskaźnikami
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            DashboardViewModel model = new DashboardViewModel();

            model.PendingCount = await _context.Events.CountAsync(e => e.Status == EventStatus.Pending);
            model.ApprovedCount = await _context.Events.CountAsync(e => e.Status == EventStatus.Approved);
            model.RejectedCount = await _context.Events.CountAsync(e => e.Status == EventStatus.Rejected);
            model.UpcomingCount = await _context.Events.CountAsync(e => e.Status == EventStatus.Approved && e.StartDate >= DateTime.Now);
            model.UserCount = await _context.Users.CountAsync();

            // średni czas od zgłoszenia do decyzji administratora (w godzinach)
            var reviewed = await _context.Events
                .Where(e => e.ReviewedDate != null)
                .ToListAsync();
            if (reviewed.Count > 0)
            {
                model.AverageReviewHours = reviewed.Average(e => (e.ReviewedDate!.Value - e.AddedDate).TotalHours);
            }

            // liczba opublikowanych wydarzeń w każdej kategorii
            var categories = await _context.Categories
                .Include(c => c.Events)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();
            foreach (var category in categories)
            {
                model.EventsPerCategory.Add(new CategoryCount
                {
                    Name = category.Name,
                    Count = category.Events.Count(e => e.Status == EventStatus.Approved)
                });
            }

            // najdłużej oczekujące zgłoszenia
            model.OldestPending = await _context.Events
                .Include(e => e.Author)
                .Where(e => e.Status == EventStatus.Pending)
                .OrderBy(e => e.AddedDate)
                .Take(5)
                .ToListAsync();

            return View(model);
        }
    }
}
