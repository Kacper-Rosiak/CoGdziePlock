using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoGdziePlock.Web.Models
{
    public class Event
    {
        [Key]
        [Display(Name = "Identyfikator wydarzenia:")]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Podaj nazwę wydarzenia.")]
        [StringLength(120, MinimumLength = 5, ErrorMessage = "Nazwa musi mieć od 5 do 120 znaków.")]
        [Display(Name = "Nazwa wydarzenia:")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dodaj opis wydarzenia.")]
        [StringLength(4000, MinimumLength = 20, ErrorMessage = "Opis musi mieć od 20 do 4000 znaków.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Opis wydarzenia:")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj datę i godzinę rozpoczęcia.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Początek wydarzenia:")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Koniec wydarzenia (opcjonalnie):")]
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Podaj miejsce wydarzenia.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Lokalizacja musi mieć od 3 do 150 znaków.")]
        [Display(Name = "Lokalizacja:")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Wybierz rodzaj wstępu.")]
        [Display(Name = "Bilety / wstęp:")]
        public TicketType TicketType { get; set; } = TicketType.Free;

        // cena w pełnych złotych – tylko dla wydarzeń płatnych
        [Range(1, 10000, ErrorMessage = "Cena musi wynosić od 1 do 10000 zł.")]
        [Display(Name = "Cena biletu (zł):")]
        public int? Price { get; set; }

        [Url(ErrorMessage = "Podaj poprawny adres strony (zaczynający się od https://).")]
        [MaxLength(300)]
        [Display(Name = "Strona wydarzenia lub biletów:")]
        public string? WebsiteUrl { get; set; }

        // nazwa pliku plakatu w katalogu wwwroot/posters
        [Display(Name = "Plakat:")]
        public string? Poster { get; set; }

        // opis plakatu odczytywany przez czytniki ekranu (tekst alternatywny)
        [MaxLength(250, ErrorMessage = "Opis plakatu może mieć maksymalnie 250 znaków.")]
        [Display(Name = "Krótki opis plakatu (dla osób niewidomych):")]
        public string? PosterAlt { get; set; }

        [Display(Name = "Status:")]
        public EventStatus Status { get; set; } = EventStatus.Pending;

        // powód odrzucenia zgłoszenia, wpisywany przez administratora
        [MaxLength(500)]
        [Display(Name = "Uwagi administratora:")]
        public string? ModerationNote { get; set; }

        [Display(Name = "Wyróżnione na stronie głównej:")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Data zgłoszenia:")]
        public DateTime AddedDate { get; set; } = DateTime.Now;

        [Display(Name = "Data decyzji administratora:")]
        public DateTime? ReviewedDate { get; set; }

        // Kategoria wydarzenia – relacja wymagana
        [Required(ErrorMessage = "Wybierz kategorię wydarzenia.")]
        [Display(Name = "Kategoria:")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Autor zgłoszenia – ustawiany w kontrolerze, a nie w formularzu
        [Display(Name = "Zgłaszający:")]
        public string? UserId { get; set; }
        public AppUser? Author { get; set; }

        #region pola pomocnicze nieodwzorowywane w bazie

        // adres plakatu – gdy autor nie dodał plakatu, wyświetlamy grafikę kategorii
        [NotMapped]
        public string PosterUrl
        {
            get
            {
                if (!string.IsNullOrEmpty(Poster))
                {
                    return "/posters/" + Poster;
                }
                return "/img/posters/placeholder.svg";
            }
        }

        [NotMapped]
        public string StatusText
        {
            get
            {
                return Status switch
                {
                    EventStatus.Approved => "Zaakceptowane",
                    EventStatus.Rejected => "Odrzucone",
                    _ => "Oczekujące na akceptację"
                };
            }
        }

        [NotMapped]
        public string TicketText
        {
            get
            {
                return TicketType switch
                {
                    TicketType.Paid => "Płatne – " + Price + " zł",
                    TicketType.Reservation => "Wymagana rezerwacja",
                    _ => "Bezpłatne"
                };
            }
        }

        #endregion
    }
}
