using CoGdziePlock.Web.Controllers;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoGdziePlock.Tests
{
    // Testy akcji kontrolera wydarzeń na bazie danych w pamięci
    public class EventsControllerTests
    {
        [Fact]
        public async Task Lista_PokazujeTylkoZaakceptowaneINadchodzace()
        {
            var db = TestHelpers.CreateDatabase();
            db.Events.Add(TestHelpers.NewEvent("Koncert zaakceptowany", 3));
            db.Events.Add(TestHelpers.NewEvent("Koncert oczekujący", 3, EventStatus.Pending));
            db.Events.Add(TestHelpers.NewEvent("Koncert, który już był", -3));
            db.SaveChanges();
            var controller = new EventsController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "gosc");

            var result = await controller.Index(null, null, null, null, null) as ViewResult;
            var model = result!.Model as EventIndexViewModel;

            Assert.Equal(1, model!.EventCount);
            Assert.Equal("Koncert zaakceptowany", model.Events[0].Title);
        }

        [Fact]
        public async Task Lista_FiltrujePoKategoriiIFrazie()
        {
            var db = TestHelpers.CreateDatabase();
            db.Events.Add(TestHelpers.NewEvent("Koncert kolęd", 2, categoryId: 1));
            db.Events.Add(TestHelpers.NewEvent("Mecz charytatywny", 2, categoryId: 2));
            db.Events.Add(TestHelpers.NewEvent("Bieg nad Wisłą", 2, categoryId: 2));
            db.SaveChanges();
            var controller = new EventsController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "gosc");

            var bySport = (await controller.Index(null, 2, null, null, null) as ViewResult)!.Model as EventIndexViewModel;
            var byPhrase = (await controller.Index("MECZ", null, null, null, null) as ViewResult)!.Model as EventIndexViewModel;

            Assert.Equal(2, bySport!.EventCount);
            Assert.Single(byPhrase!.Events);
            Assert.Equal("Mecz charytatywny", byPhrase.Events[0].Title);
        }

        [Fact]
        public async Task Zgloszenie_ZDataWPrzeszlosci_NieJestZapisywane()
        {
            var db = TestHelpers.CreateDatabase();
            var controller = new EventsController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "autor");
            var ev = TestHelpers.NewEvent("Wydarzenie z przeszłości", -1);

            var result = await controller.Create(ev, null);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.Empty(db.Events);
        }

        [Fact]
        public async Task Zgloszenie_PlatneBezCeny_JestBledem()
        {
            var db = TestHelpers.CreateDatabase();
            var controller = new EventsController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "autor");
            var ev = TestHelpers.NewEvent("Koncert płatny", 5);
            ev.TicketType = TicketType.Paid;
            ev.Price = null;

            await controller.Create(ev, null);

            Assert.True(controller.ModelState.ContainsKey("Price"));
            Assert.Empty(db.Events);
        }

        [Fact]
        public async Task Zgloszenie_PoprawneDane_CzekaNaAkceptacje()
        {
            var db = TestHelpers.CreateDatabase();
            var controller = new EventsController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "autor");
            var ev = TestHelpers.NewEvent("Warsztaty programowania", 5);
            ev.Status = EventStatus.Approved; // próba „oszukania” – status ustawia system

            var result = await controller.Create(ev, null);

            Assert.IsType<RedirectToActionResult>(result);
            var saved = db.Events.Single();
            Assert.Equal(EventStatus.Pending, saved.Status);
            Assert.Equal("autor", saved.UserId);
        }

        [Fact]
        public async Task Szczegoly_OczekujacegoWydarzenia_NieSaWidoczneDlaGoscia()
        {
            var db = TestHelpers.CreateDatabase();
            var ev = TestHelpers.NewEvent("Zgłoszenie oczekujące", 5, EventStatus.Pending);
            db.Events.Add(ev);
            db.SaveChanges();
            var controller = new EventsController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "ktos-inny");

            var result = await controller.Details(ev.EventId);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edycja_CudzegoZgloszenia_JestZabroniona()
        {
            var db = TestHelpers.CreateDatabase();
            var ev = TestHelpers.NewEvent("Zgłoszenie Jana", 5, EventStatus.Pending);
            db.Events.Add(ev);
            db.SaveChanges();
            var controller = new EventsController(db, new FakeWebHostEnvironment());
            TestHelpers.LogIn(controller, "ktos-inny");

            var result = await controller.Edit(ev.EventId);

            Assert.IsType<ForbidResult>(result);
        }
    }
}
