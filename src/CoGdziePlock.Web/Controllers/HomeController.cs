using System.Diagnostics;
using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Strona główna: wyróżnione i najbliższe wydarzenia
        public async Task<IActionResult> Index()
        {
            HomeViewModel model = new HomeViewModel();

            // wydarzenia zaakceptowane, które jeszcze się nie zakończyły
            var upcoming = _context.Events
                .Include(e => e.Category)
                .Where(e => e.Status == EventStatus.Approved)
                .Where(e => (e.EndDate ?? e.StartDate) >= DateTime.Now)
                .OrderBy(e => e.StartDate);

            model.Featured = await upcoming
                .Where(e => e.IsFeatured == true)
                .Take(6)
                .ToListAsync();

            // jeżeli administrator nic nie wyróżnił – pokazujemy najbliższe wydarzenia
            if (model.Featured.Count == 0)
            {
                model.Featured = await upcoming.Take(6).ToListAsync();
            }

            model.Upcoming = await upcoming.Take(10).ToListAsync();
            model.UpcomingCount = await upcoming.CountAsync();

            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Terms()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Deklaracja dostępności (wymagana przez Zarządzenie Rektora 14/2021)
        public IActionResult Accessibility()
        {
            return View();
        }

        public async Task<IActionResult> Sitemap()
        {
            var categories = await _context.Categories
                .Where(c => c.Display == true)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();
            return View(categories);
        }

        // Strona dla nieobsłużonych błędów (tylko w wersji produkcyjnej)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Przyjazne strony błędów HTTP, np. 404
        public IActionResult StatusCodePage(int id)
        {
            Response.StatusCode = id;
            ViewData["Code"] = id;
            return View();
        }
    }
}
