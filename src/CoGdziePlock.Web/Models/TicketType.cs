using System.ComponentModel.DataAnnotations;

namespace CoGdziePlock.Web.Models
{
    // Rodzaj wstępu na wydarzenie
    public enum TicketType
    {
        [Display(Name = "Bezpłatne")]
        Free = 0,

        [Display(Name = "Płatne")]
        Paid = 1,

        [Display(Name = "Wymagana rezerwacja")]
        Reservation = 2
    }
}
