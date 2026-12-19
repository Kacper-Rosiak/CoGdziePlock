using CoGdziePlock.Web.Models;

namespace CoGdziePlock.Tests
{
    // Testy atrybutów walidacji w klasach modelu
    public class ModelValidationTests
    {
        private static Event ValidEvent()
        {
            return TestHelpers.NewEvent("Koncert kolęd", 5);
        }

        [Fact]
        public void PoprawneWydarzenie_NieMaBledow()
        {
            var errors = TestHelpers.Validate(ValidEvent());

            Assert.Empty(errors);
        }

        [Fact]
        public void ZbytKrotkaNazwa_JestBledem()
        {
            var ev = ValidEvent();
            ev.Title = "Abc";

            var errors = TestHelpers.Validate(ev);

            Assert.Contains(errors, e => e.MemberNames.Contains("Title"));
        }

        [Fact]
        public void BrakOpisu_JestBledem()
        {
            var ev = ValidEvent();
            ev.Description = "";

            var errors = TestHelpers.Validate(ev);

            Assert.Contains(errors, e => e.MemberNames.Contains("Description"));
        }

        [Fact]
        public void CenaPozaZakresem_JestBledem()
        {
            var ev = ValidEvent();
            ev.Price = 20000;

            var errors = TestHelpers.Validate(ev);

            Assert.Contains(errors, e => e.MemberNames.Contains("Price"));
        }

        [Fact]
        public void NiepoprawnyAdresStrony_JestBledem()
        {
            var ev = ValidEvent();
            ev.WebsiteUrl = "to nie jest adres";

            var errors = TestHelpers.Validate(ev);

            Assert.Contains(errors, e => e.MemberNames.Contains("WebsiteUrl"));
        }

        [Fact]
        public void Rejestracja_RozneHasla_SaBledem()
        {
            var model = new RegisterViewModel
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                Email = "jan@example.com",
                Password = "Haslo123!",
                ConfirmPassword = "Inne123!",
                AcceptTerms = false
            };

            var errors = TestHelpers.Validate(model);

            Assert.Contains(errors, e => e.MemberNames.Contains("ConfirmPassword"));
        }

        [Fact]
        public void Logowanie_NiepoprawnyEmail_JestBledem()
        {
            var model = new LoginViewModel { Email = "jan.example.com", Password = "Haslo123!" };

            var errors = TestHelpers.Validate(model);

            Assert.Contains(errors, e => e.MemberNames.Contains("Email"));
        }

        [Fact]
        public void PelneImieINazwisko_LaczyDaneUzytkownika()
        {
            var user = new AppUser { FirstName = "Anna", LastName = "Nowak" };

            Assert.Equal("Anna Nowak", user.FullName);
        }
    }
}
