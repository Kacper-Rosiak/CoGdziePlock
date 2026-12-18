using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoGdziePlock.Web.Models
{
    // Użytkownik aplikacji – rozszerzenie standardowego użytkownika ASP.NET Core Identity
    public class AppUser : IdentityUser
    {
        [Display(Name = "Imię:")]
        [MaxLength(30, ErrorMessage = "Imię nie może być dłuższe niż 30 znaków.")]
        public string? FirstName { get; set; }

        [Display(Name = "Nazwisko:")]
        [MaxLength(50, ErrorMessage = "Nazwisko nie może być dłuższe niż 50 znaków.")]
        public string? LastName { get; set; }

        [Display(Name = "Data rejestracji:")]
        public DateTime RegisteredDate { get; set; } = DateTime.Now;

        #region dodatkowe pole nieodwzorowywane w bazie

        [NotMapped]
        [Display(Name = "Imię i nazwisko:")]
        public string FullName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(FirstName) && string.IsNullOrWhiteSpace(LastName))
                {
                    return "Nie podano";
                }
                return $"{FirstName} {LastName}".Trim();
            }
        }

        #endregion

        // Wydarzenia zgłoszone przez użytkownika
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
