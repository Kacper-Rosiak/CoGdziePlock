using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace CoGdziePlock.Tests
{
    // Metody pomocnicze wspólne dla testów
    public static class TestHelpers
    {
        // Sprawdza atrybuty walidacji modelu (tak jak robi to MVC) i zwraca listę błędów
        public static List<ValidationResult> Validate(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model);
            Validator.TryValidateObject(model, context, results, validateAllProperties: true);
            return results;
        }

        // Nowa, pusta baza danych w pamięci (każdy test ma własną)
        public static ApplicationDbContext CreateDatabase()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("Testy_" + Guid.NewGuid())
                .Options;

            var context = new ApplicationDbContext(options);
            context.Categories.Add(new Category { CategoryId = 1, Name = "Kultura", Icon = "music-note-beamed", SortOrder = 1 });
            context.Categories.Add(new Category { CategoryId = 2, Name = "Sport", Icon = "trophy", SortOrder = 2 });
            context.Users.Add(new AppUser { Id = "autor", UserName = "autor@example.com", FirstName = "Jan", LastName = "Kowalski" });
            context.SaveChanges();
            return context;
        }

        // Przykładowe wydarzenie
        public static Event NewEvent(string title, int daysFromToday, EventStatus status = EventStatus.Approved, int categoryId = 1)
        {
            return new Event
            {
                Title = title,
                Description = "Opis wydarzenia testowego o odpowiedniej długości.",
                StartDate = DateTime.Now.AddDays(daysFromToday),
                Location = "Płock, Stary Rynek",
                CategoryId = categoryId,
                UserId = "autor",
                Status = status
            };
        }

        // „Loguje” użytkownika w kontrolerze – ustawia jego identyfikator i rolę
        public static void LogIn(Controller controller, string userId, string? role = null)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
            if (role != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"))
            };
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
        }
    }

    // TempData w testach – przechowuje dane tylko w pamięci
    public class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context)
        {
            return new Dictionary<string, object>();
        }

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }

    // Udawane środowisko aplikacji – katalog wwwroot w folderze tymczasowym
    public class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = Path.Combine(Path.GetTempPath(), "cgp_" + Guid.NewGuid());
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "CoGdziePlock.Tests";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public string EnvironmentName { get; set; } = "Testing";
    }
}
