using System.Security.Claims;
using System.Text;
using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Events
        // Lista wydarzeń z wyszukiwarką, filtrami i stronicowaniem
        public async Task<IActionResult> Index(string? Fraza, int? Kategoria, TicketType? Wstep,
            DateTime? Od, DateTime? Do, string Sortowanie = "data", int PageNumber = 1)
        {
            EventIndexViewModel model = new EventIndexViewModel
            {
                Phrase = Fraza,
                CategoryId = Kategoria,
                Ticket = Wstep,
                DateFrom = Od,
                DateTo = Do,
                Sort = Sortowanie,
                PageNumber = PageNumber
            };

            // tylko zaakceptowane wydarzenia, które jeszcze się nie zakończyły
            var events = _context.Events
                .Include(e => e.Category)
                .Where(e => e.Status == EventStatus.Approved)
                .Where(e => (e.EndDate ?? e.StartDate) >= DateTime.Now);

            // wyszukiwanie frazy w nazwie, miejscu i opisie
            if (!string.IsNullOrEmpty(Fraza))
            {
                string phrase = Fraza.ToLower();
                events = events.Where(e => e.Title.ToLower().Contains(phrase)
                                        || e.Location.ToLower().Contains(phrase)
                                        || e.Description.ToLower().Contains(phrase));
            }

            if (Kategoria != null)
            {
                events = events.Where(e => e.CategoryId == Kategoria);
                model.CategoryName = await _context.Categories
                    .Where(c => c.CategoryId == Kategoria)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync();
            }

            if (Wstep != null)
            {
                events = events.Where(e => e.TicketType == Wstep);
            }

            if (Od != null)
            {
                events = events.Where(e => (e.EndDate ?? e.StartDate) >= Od.Value.Date);
            }

            if (Do != null)
            {
                // do końca wybranego dnia
                events = events.Where(e => e.StartDate < Do.Value.Date.AddDays(1));
            }

            // sortowanie
            if (Sortowanie == "nazwa")
            {
                events = events.OrderBy(e => e.Title);
            }
            else if (Sortowanie == "nowe")
            {
                events = events.OrderByDescending(e => e.AddedDate);
            }
            else
            {
                events = events.OrderBy(e => e.StartDate);
            }

            // stronicowanie: pomijamy wydarzenia z poprzednich stron i pobieramy jedną stronę
            model.EventCount = await events.CountAsync();
            model.Events = await events
                .Skip((PageNumber - 1) * model.PageSize)
                .Take(model.PageSize)
                .ToListAsync();

            ViewData["Kategorie"] = await _context.Categories
                .Where(c => c.Display == true)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            return View(model);
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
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

            bool isAuthor = ev.UserId == GetUserId();
            bool isAdmin = User.IsInRole("admin");

            // wydarzenie niezaakceptowane widzi tylko jego autor i administrator
            if (ev.Status != EventStatus.Approved && !isAuthor && !isAdmin)
            {
                return NotFound();
            }

            ViewData["IsAuthor"] = isAuthor;

            // podobne wydarzenia – z tej samej kategorii
            ViewData["Similar"] = await _context.Events
                .Include(e => e.Category)
                .Where(e => e.Status == EventStatus.Approved)
                .Where(e => e.CategoryId == ev.CategoryId && e.EventId != ev.EventId)
                .Where(e => e.StartDate >= DateTime.Now)
                .OrderBy(e => e.StartDate)
                .Take(3)
                .ToListAsync();

            return View(ev);
        }

        // GET: Events/Calendar?rok=2026&miesiac=12&dzien=2026-12-20
        public async Task<IActionResult> Calendar(int? rok, int? miesiac, DateTime? dzien)
        {
            int year = rok ?? DateTime.Today.Year;
            int month = miesiac ?? DateTime.Today.Month;

            if (month < 1 || month > 12 || year < 2000 || year > 2100)
            {
                return BadRequest();
            }

            // bez parametrów pokazujemy dzisiejszy dzień
            if (rok == null && miesiac == null && dzien == null)
            {
                dzien = DateTime.Today;
            }

            CalendarViewModel model = new CalendarViewModel
            {
                Year = year,
                Month = month,
                SelectedDay = dzien
            };

            // Siatka kalendarza ma 6 tygodni (42 dni) i zaczyna się w poniedziałek.
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            int daysBeforeMonth = ((int)firstDayOfMonth.DayOfWeek + 6) % 7; // poniedziałek = 0
            DateTime gridStart = firstDayOfMonth.AddDays(-daysBeforeMonth);
            DateTime gridEnd = gridStart.AddDays(42);

            // wszystkie zaakceptowane wydarzenia widoczne w siatce
            List<Event> events = await _context.Events
                .Include(e => e.Category)
                .Where(e => e.Status == EventStatus.Approved)
                .Where(e => e.StartDate >= gridStart && e.StartDate < gridEnd)
                .OrderBy(e => e.StartDate)
                .ToListAsync();

            for (int i = 0; i < 42; i++)
            {
                DateTime date = gridStart.AddDays(i);
                model.Days.Add(new CalendarDay
                {
                    Date = date,
                    IsCurrentMonth = date.Month == month,
                    IsToday = date == DateTime.Today,
                    IsSelected = dzien != null && date == dzien.Value.Date,
                    EventCount = events.Count(e => e.StartDate.Date == date)
                });
            }

            // pod kalendarzem: wydarzenia wybranego dnia albo całego miesiąca
            if (dzien != null)
            {
                model.Events = events.Where(e => e.StartDate.Date == dzien.Value.Date).ToList();
            }
            else
            {
                model.Events = events.Where(e => e.StartDate.Month == month).ToList();
            }

            return View(model);
        }

        // GET: Events/Ics/5
        // Plik .ics pozwala dodać wydarzenie do kalendarza w telefonie, Google lub Outlooku
        public async Task<IActionResult> Ics(int id)
        {
            var ev = await _context.Events.FirstOrDefaultAsync(e => e.EventId == id && e.Status == EventStatus.Approved);
            if (ev == null)
            {
                return NotFound();
            }

            DateTime end = ev.EndDate ?? ev.StartDate.AddHours(2);

            StringBuilder ics = new StringBuilder();
            ics.AppendLine("BEGIN:VCALENDAR");
            ics.AppendLine("VERSION:2.0");
            ics.AppendLine("PRODID:-//CoGdziePlock//PL");
            ics.AppendLine("BEGIN:VEVENT");
            ics.AppendLine("UID:wydarzenie-" + ev.EventId + "@cogdzieplock.pl");
            ics.AppendLine("DTSTAMP:" + DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'"));
            ics.AppendLine("DTSTART:" + ev.StartDate.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'"));
            ics.AppendLine("DTEND:" + end.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'"));
            ics.AppendLine("SUMMARY:" + ev.Title.Replace(",", "\\,"));
            ics.AppendLine("LOCATION:" + ev.Location.Replace(",", "\\,"));
            ics.AppendLine("END:VEVENT");
            ics.AppendLine("END:VCALENDAR");

            byte[] bytes = Encoding.UTF8.GetBytes(ics.ToString());
            return File(bytes, "text/calendar", "wydarzenie-" + ev.EventId + ".ics");
        }

        // ------------------------------------------------------------------
        // Metody pomocnicze
        // ------------------------------------------------------------------

        // Identyfikator zalogowanego użytkownika
        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
