using System.ComponentModel.DataAnnotations;

namespace CoGdziePlock.Web.Models
{
    public class Category
    {
        [Key]
        [Display(Name = "Identyfikator kategorii:")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Podaj nazwę kategorii.")]
        [MaxLength(40, ErrorMessage = "Nazwa kategorii może mieć maksymalnie 40 znaków.")]
        [Display(Name = "Nazwa kategorii:")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Opis może mieć maksymalnie 200 znaków.")]
        [Display(Name = "Opis:")]
        public string? Description { get; set; }

        // nazwa ikony z biblioteki Bootstrap Icons, np. "trophy" (wyświetlana jako bi bi-trophy)
        [Required(ErrorMessage = "Podaj nazwę ikony.")]
        [MaxLength(30)]
        [Display(Name = "Ikona (Bootstrap Icons):")]
        public string Icon { get; set; } = "star";

        [Required(ErrorMessage = "Podaj kolejność wyświetlania.")]
        [Range(0, 100, ErrorMessage = "Kolejność musi być liczbą od 0 do 100.")]
        [Display(Name = "Kolejność w menu:")]
        public int SortOrder { get; set; }

        [Display(Name = "Czy kategoria jest widoczna?")]
        public bool Display { get; set; } = true;

        // Wydarzenia należące do kategorii
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
