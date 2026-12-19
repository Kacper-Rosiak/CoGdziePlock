using CoGdziePlock.Web.Controllers;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoGdziePlock.Tests
{
    // Testy moderacji zgłoszeń i zarządzania kategoriami
    public class AdminControllersTests
    {
        [Fact]
        public async Task Akceptacja_PublikujeWydarzenie()
        {
            var db = TestHelpers.CreateDatabase();
            var ev = TestHelpers.NewEvent("Do akceptacji", 5, EventStatus.Pending);
            db.Events.Add(ev);
            db.SaveChanges();
            var controller = new ModerationController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "admin", "admin");

            await controller.Approve(ev.EventId);

            Assert.Equal(EventStatus.Approved, ev.Status);
            Assert.NotNull(ev.ReviewedDate);
        }

        [Fact]
        public async Task Odrzucenie_BezPowodu_NieZmieniaStatusu()
        {
            var db = TestHelpers.CreateDatabase();
            var ev = TestHelpers.NewEvent("Do odrzucenia", 5, EventStatus.Pending);
            db.Events.Add(ev);
            db.SaveChanges();
            var controller = new ModerationController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "admin", "admin");

            var result = await controller.Reject(ev.EventId, "");

            Assert.IsType<ViewResult>(result);
            Assert.Equal(EventStatus.Pending, ev.Status);
        }

        [Fact]
        public async Task Odrzucenie_ZPowodem_ZapisujePowod()
        {
            var db = TestHelpers.CreateDatabase();
            var ev = TestHelpers.NewEvent("Do odrzucenia", 5, EventStatus.Pending);
            db.Events.Add(ev);
            db.SaveChanges();
            var controller = new ModerationController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "admin", "admin");

            await controller.Reject(ev.EventId, "Brak informacji o organizatorze.");

            Assert.Equal(EventStatus.Rejected, ev.Status);
            Assert.Equal("Brak informacji o organizatorze.", ev.ModerationNote);
        }

        [Fact]
        public async Task UsuniecieKategoriiZWydarzeniami_JestBlokowane()
        {
            var db = TestHelpers.CreateDatabase();
            db.Events.Add(TestHelpers.NewEvent("Koncert", 5, categoryId: 1));
            db.SaveChanges();
            var controller = new CategoriesController(db);
            TestHelpers.LogIn(controller, "admin", "admin");

            await controller.Delete(1);

            Assert.Equal(2, db.Categories.Count());
            Assert.NotNull(controller.TempData["Error"]);
        }
    }
}
