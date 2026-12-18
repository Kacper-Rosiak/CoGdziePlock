using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Data
{
    // Wypełnia bazę danymi startowymi: role, konta testowe, kategorie i przykładowe wydarzenia
    public static class AppSeeder
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var dbContext = services.GetRequiredService<ApplicationDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();

            // Tworzymy bazę danych na podstawie migracji (gdy migracji jeszcze nie ma – na podstawie modelu)
            if (dbContext.Database.GetMigrations().Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            else
            {
                await dbContext.Database.EnsureCreatedAsync();
            }

            // 1. Role
            string[] roles = { "admin", "user" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Konta testowe
            var admin = await CreateUser(userManager, "admin@cogdzieplock.pl", "Admin123!", "Adam", "Kowalski", "admin");
            var jan = await CreateUser(userManager, "jan.kowalski@example.com", "Uzytkownik1!", "Jan", "Kowalski", "user");
            var anna = await CreateUser(userManager, "anna.nowak@example.com", "Uzytkownik1!", "Anna", "Nowak", "user");

            // 3. Kategorie
            if (!dbContext.Categories.Any())
            {
                dbContext.Categories.AddRange(
                    new Category { Name = "Nauka", Icon = "lightbulb", SortOrder = 1, Description = "Wykłady, warsztaty i spotkania popularnonaukowe." },
                    new Category { Name = "Dla dzieci", Icon = "balloon", SortOrder = 2, Description = "Zajęcia, spektakle i animacje dla najmłodszych." },
                    new Category { Name = "Kultura", Icon = "music-note-beamed", SortOrder = 3, Description = "Koncerty, wystawy, teatr i kino." },
                    new Category { Name = "Sport", Icon = "trophy", SortOrder = 4, Description = "Mecze, biegi i turnieje amatorskie." },
                    new Category { Name = "Studenckie", Icon = "mortarboard", SortOrder = 5, Description = "Imprezy i inicjatywy studentów płockich uczelni." },
                    new Category { Name = "Charytatywne", Icon = "heart", SortOrder = 6, Description = "Zbiórki, akcje wolontariackie i koncerty charytatywne." }
                );
                await dbContext.SaveChangesAsync();
            }

            // 4. Przykładowe wydarzenia (daty liczone od dnia uruchomienia aplikacji)
            if (!dbContext.Events.Any())
            {
                int nauka = dbContext.Categories.First(c => c.Name == "Nauka").CategoryId;
                int dzieci = dbContext.Categories.First(c => c.Name == "Dla dzieci").CategoryId;
                int kultura = dbContext.Categories.First(c => c.Name == "Kultura").CategoryId;
                int sport = dbContext.Categories.First(c => c.Name == "Sport").CategoryId;
                int studenckie = dbContext.Categories.First(c => c.Name == "Studenckie").CategoryId;
                int charytatywne = dbContext.Categories.First(c => c.Name == "Charytatywne").CategoryId;

                dbContext.Events.AddRange(
                    NewEvent("Jarmark Bożonarodzeniowy na Starym Rynku", kultura, 1, 12, 8, "Płock, Stary Rynek", TicketType.Free, null, admin.Id, EventStatus.Approved, true, "jarmark.svg",
                        "Kilkadziesiąt stoisk z rękodziełem, regionalnymi przysmakami i ozdobami świątecznymi. Codziennie o 17:00 występy chórów i zespołów z płockich szkół. Wstęp wolny."),
                    NewEvent("Bieg Mikołajkowy nad Wisłą", sport, 2, 10, 2, "Płock, Molo – Plaża Miejska", TicketType.Paid, 30, anna.Id, EventStatus.Approved, false, "bieg.svg",
                        "Świąteczny bieg na dystansie 5 km wzdłuż Wisły. Każdy uczestnik otrzymuje czapkę Mikołaja i pamiątkowy medal. Część opłaty startowej trafi na rzecz płockiego hospicjum."),
                    NewEvent("Warsztaty robotyki dla dzieci", dzieci, 3, 10, 2, "Płock, Książnica Płocka, ul. Kościuszki 6", TicketType.Reservation, null, jan.Id, EventStatus.Approved, false, "robotyka.svg",
                        "Dzieci w wieku 7–12 lat zbudują i zaprogramują własnego robota z klocków. Liczba miejsc ograniczona – obowiązuje wcześniejsza rezerwacja telefoniczna."),
                    NewEvent("Zbiórka darów dla schroniska", charytatywne, 4, 11, 3, "Płock, Stary Rynek – namiot wolontariuszy", TicketType.Free, null, anna.Id, EventStatus.Approved, false, "schronisko.svg",
                        "Zbieramy karmę, koce i zabawki dla zwierząt z płockiego schroniska. Na miejscu będzie można porozmawiać z wolontariuszami o adopcji."),
                    NewEvent("Mecz charytatywny – Gramy dla Hospicjum", sport, 5, 17, 2, "Płock, Stadion im. Kazimierza Górskiego", TicketType.Paid, 20, jan.Id, EventStatus.Approved, true, "mecz.svg",
                        "Drużyna płockich samorządowców zmierzy się z reprezentacją lokalnych mediów. Cały dochód ze sprzedaży biletów zostanie przekazany na rzecz hospicjum."),
                    NewEvent("Wykład: Sztuczna inteligencja w medycynie", nauka, 6, 17, 2, "Płock, Szkoła Wyższa im. Pawła Włodkowica, al. Kilińskiego 12", TicketType.Free, null, admin.Id, EventStatus.Approved, false, "wyklad.svg",
                        "Otwarty wykład o tym, jak algorytmy uczenia maszynowego pomagają lekarzom w diagnostyce obrazowej. Po wykładzie sesja pytań i odpowiedzi."),
                    NewEvent("Koncert kolęd w Bazylice Katedralnej", kultura, 8, 18, 2, "Płock, Bazylika Katedralna, ul. Tumska 3", TicketType.Free, null, admin.Id, EventStatus.Approved, true, "koledy.svg",
                        "Tradycyjne polskie kolędy i pastorałki w wykonaniu chóru i orkiestry kameralnej. Wstęp wolny, zbiórka do puszek na rzecz Caritas."),
                    NewEvent("Spektakl „Opowieść wigilijna” dla rodzin", dzieci, 9, 16, 2, "Płock, Teatr Dramatyczny, ul. Nowy Rynek 11", TicketType.Paid, 35, jan.Id, EventStatus.Approved, false, "spektakl.svg",
                        "Familijna adaptacja klasycznej opowieści Charlesa Dickensa. Spektakl dla widzów od 6. roku życia, czas trwania ok. 90 minut."),
                    NewEvent("Sylwester pod gwiazdami na Wzgórzu Tumskim", kultura, 14, 22, 4, "Płock, Wzgórze Tumskie", TicketType.Free, null, admin.Id, EventStatus.Approved, true, "sylwester.svg",
                        "Miejskie powitanie Nowego Roku z koncertem na żywo i widokiem na Wisłę. Pokaz świetlny zamiast fajerwerków – przyjazny dla zwierząt."),
                    NewEvent("Studencki turniej e-sportowy", studenckie, 15, 12, 6, "Płock, Szkoła Wyższa im. Pawła Włodkowica, al. Kilińskiego 12", TicketType.Free, null, anna.Id, EventStatus.Approved, false, "esport.svg",
                        "Rozgrywki drużynowe 5 na 5 dla studentów płockich uczelni. Zapisy drużyn do dnia poprzedzającego turniej."),
                    NewEvent("Wieczór gier planszowych w klubie studenckim", studenckie, 11, 19, 3, "Płock, Klub Studencki, ul. 3 Maja 8", TicketType.Free, null, jan.Id, EventStatus.Pending, false, "planszowki.svg",
                        "Ponad 100 tytułów do wypróbowania, turniej i drobne nagrody. Przynieś własną grę!"),
                    NewEvent("Warsztaty pierwszej pomocy", nauka, 12, 9, 3, "Płock, Centrum Edukacji, ul. Kolegialna 4", TicketType.Reservation, null, anna.Id, EventStatus.Pending, false, "pierwsza-pomoc.svg",
                        "Praktyczne zajęcia z resuscytacji krążeniowo-oddechowej i użycia defibrylatora AED, prowadzone przez ratowników medycznych."),
                    NewEvent("Koncert rockowy – zespoły z Mazowsza", kultura, 20, 20, 3, "Płock, Orlen Arena", TicketType.Paid, 60, jan.Id, EventStatus.Rejected, false, "rock.svg",
                        "Wieczór z muzyką rockową w wykonaniu zespołów z regionu.")
                );
                await dbContext.SaveChangesAsync();

                // powód odrzucenia dla przykładowego odrzuconego zgłoszenia
                var rejected = dbContext.Events.First(e => e.Status == EventStatus.Rejected);
                rejected.ModerationNote = "Brak informacji o organizatorze i potwierdzenia terminu – prosimy o uzupełnienie opisu i ponowne zgłoszenie.";
                await dbContext.SaveChangesAsync();
            }
        }

        // Tworzy konto użytkownika (jeżeli jeszcze nie istnieje) i przypisuje mu rolę
        private static async Task<AppUser> CreateUser(UserManager<AppUser> userManager, string email, string password,
            string firstName, string lastName, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null)
            {
                return user;
            }

            user = new AppUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                RegisteredDate = DateTime.Now.AddDays(-30)
            };

            await userManager.CreateAsync(user, password);
            await userManager.AddToRoleAsync(user, role);
            return user;
        }

        // Tworzy obiekt wydarzenia; daysFromToday – za ile dni, hour – godzina rozpoczęcia
        private static Event NewEvent(string title, int categoryId, int daysFromToday, int hour, int hours,
            string location, TicketType ticket, int? price, string userId, EventStatus status, bool featured,
            string poster, string description)
        {
            DateTime start = DateTime.Today.AddDays(daysFromToday).AddHours(hour);
            return new Event
            {
                Title = title,
                CategoryId = categoryId,
                StartDate = start,
                EndDate = start.AddHours(hours),
                Location = location,
                TicketType = ticket,
                Price = price,
                UserId = userId,
                Status = status,
                IsFeatured = featured,
                Poster = poster,
                PosterAlt = "Plakat wydarzenia " + title,
                Description = description,
                AddedDate = DateTime.Now.AddDays(-3),
                ReviewedDate = status == EventStatus.Pending ? null : DateTime.Now.AddDays(-2)
            };
        }
    }
}
