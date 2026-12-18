using System.ComponentModel.DataAnnotations;

namespace CoGdziePlock.Web.Models
{
    // Status zgłoszenia wydarzenia
    public enum EventStatus
    {
        [Display(Name = "Oczekujące na akceptację")]
        Pending = 0,

        [Display(Name = "Zaakceptowane")]
        Approved = 1,

        [Display(Name = "Odrzucone")]
        Rejected = 2
    }
}
