using System.Security.Claims;
using System.Text;
using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Infrastructure;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public EventsController(ApplicationDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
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

        // GET: Events/Create
        [Authorize]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();

            // domyślnie: za tydzień o 18:00
            Event ev = new Event
            {
                StartDate = DateTime.Today.AddDays(7).AddHours(18)
            };
            return View(ev);
        }

        // POST: Events/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,StartDate,EndDate,Location,TicketType,Price,WebsiteUrl,PosterAlt,CategoryId")] Event ev, IFormFile? poster)
        {
            CheckEventData(ev);

            if (poster != null && ModelState.IsValid)
            {
                var upload = new ImageFileUpload(_hostingEnvironment);
                FileSendResult result = upload.SendFile(poster, "posters");
                if (result.Success)
                {
                    ev.Poster = result.Name;
                }
                else
                {
                    ModelState.AddModelError("Poster", result.Error ?? "Błąd zapisu plakatu.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(ev);
            }

            // dane uzupełniane przez system, a nie przez formularz
            ev.UserId = GetUserId();
            ev.AddedDate = DateTime.Now;
            ev.Status = EventStatus.Pending; // każde zgłoszenie czeka na akceptację administratora
            if (string.IsNullOrWhiteSpace(ev.PosterAlt))
            {
                ev.PosterAlt = "Plakat wydarzenia " + ev.Title;
            }

            _context.Add(ev);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Wydarzenie zostało zgłoszone i czeka na akceptację administratora.";
            return RedirectToAction(nameof(Details), new { id = ev.EventId });
        }

        // GET: Events/Edit/5
        [Authorize]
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

            // edytować może tylko autor i tylko zgłoszenie jeszcze nieopublikowane
            if (ev.UserId != GetUserId() || ev.Status == EventStatus.Approved)
            {
                return Forbid();
            }

            await LoadCategories();
            return View(ev);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Title,Description,StartDate,EndDate,Location,TicketType,Price,WebsiteUrl,PosterAlt,CategoryId")] Event formData, IFormFile? poster)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            if (ev.UserId != GetUserId() || ev.Status == EventStatus.Approved)
            {
                return Forbid();
            }

            CheckEventData(formData);

            if (poster != null && ModelState.IsValid)
            {
                var upload = new ImageFileUpload(_hostingEnvironment);
                FileSendResult result = upload.SendFile(poster, "posters");
                if (result.Success)
                {
                    upload.DeleteFile(ev.Poster, "posters");
                    ev.Poster = result.Name;
                }
                else
                {
                    ModelState.AddModelError("Poster", result.Error ?? "Błąd zapisu plakatu.");
                }
            }

            if (!ModelState.IsValid)
            {
                formData.EventId = id;
                formData.Poster = ev.Poster;
                await LoadCategories();
                return View(formData);
            }

            // przepisujemy tylko pola z formularza – autor, status i daty pozostają bez zmian
            CopyFormData(formData, ev);

            // poprawione zgłoszenie wraca do kolejki moderacji
            ev.Status = EventStatus.Pending;
            ev.ModerationNote = null;
            ev.ReviewedDate = null;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Zmiany zapisane. Zgłoszenie ponownie czeka na akceptację administratora.";
            return RedirectToAction(nameof(Details), new { id = ev.EventId });
        }

        // POST: Events/Delete/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            if (ev.UserId != GetUserId())
            {
                return Forbid();
            }

            new ImageFileUpload(_hostingEnvironment).DeleteFile(ev.Poster, "posters");
            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Zgłoszenie zostało usunięte.";
            return RedirectToAction(nameof(MyEvents));
        }

        // GET: Events/MyEvents
        // Panel „Moje zgłoszenia” zalogowanego użytkownika
        [Authorize]
        public async Task<IActionResult> MyEvents(EventStatus? status)
        {
            string? userId = GetUserId();

            ViewData["Author"] = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            ViewData["Status"] = status;

            var myEvents = await _context.Events
                .Include(e => e.Category)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.AddedDate)
                .ToListAsync();

            // liczby zgłoszeń w zakładkach
            ViewData["PendingCount"] = myEvents.Count(e => e.Status == EventStatus.Pending);
            ViewData["ApprovedCount"] = myEvents.Count(e => e.Status == EventStatus.Approved);
            ViewData["RejectedCount"] = myEvents.Count(e => e.Status == EventStatus.Rejected);
            ViewData["AllCount"] = myEvents.Count;

            if (status != null)
            {
                myEvents = myEvents.Where(e => e.Status == status).ToList();
            }

            return View(myEvents);
        }

        // ------------------------------------------------------------------
        // Metody pomocnicze
        // ------------------------------------------------------------------

        // Identyfikator zalogowanego użytkownika
        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Lista kategorii do formularza
        private async Task LoadCategories()
        {
            ViewData["Kategorie"] = await _context.Categories
                .Where(c => c.Display == true)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();
        }

        // Reguły, których nie da się zapisać samymi atrybutami w modelu
        private void CheckEventData(Event ev)
        {
            if (ev.StartDate <= DateTime.Now)
            {
                ModelState.AddModelError("StartDate", "Wydarzenie musi odbyć się w przyszłości.");
            }

            if (ev.EndDate != null && ev.EndDate <= ev.StartDate)
            {
                ModelState.AddModelError("EndDate", "Zakończenie musi nastąpić po rozpoczęciu wydarzenia.");
            }

            if (ev.TicketType == TicketType.Paid && ev.Price == null)
            {
                ModelState.AddModelError("Price", "Dla wydarzenia płatnego podaj cenę biletu.");
            }

            // wydarzenie bezpłatne lub z rezerwacją nie ma ceny
            if (ev.TicketType != TicketType.Paid)
            {
                ev.Price = null;
                ModelState.Remove("Price");
            }
        }

        // Przepisuje pola z formularza do wydarzenia zapisanego w bazie
        private static void CopyFormData(Event from, Event to)
        {
            to.Title = from.Title;
            to.Description = from.Description;
            to.StartDate = from.StartDate;
            to.EndDate = from.EndDate;
            to.Location = from.Location;
            to.TicketType = from.TicketType;
            to.Price = from.Price;
            to.WebsiteUrl = from.WebsiteUrl;
            to.PosterAlt = from.PosterAlt;
            to.CategoryId = from.CategoryId;
        }
    }
}
