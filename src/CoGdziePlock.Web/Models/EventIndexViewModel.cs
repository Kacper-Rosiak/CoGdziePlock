namespace CoGdziePlock.Web.Models
{
    // Dane dla strony z listą wydarzeń: wyniki, filtry i stronicowanie
    public class EventIndexViewModel
    {
        public List<Event> Events { get; set; } = new List<Event>();

        // wartości filtrów wybrane przez użytkownika
        public string? Phrase { get; set; }
        public int? CategoryId { get; set; }
        public TicketType? Ticket { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Sort { get; set; } = "data";

        // stronicowanie
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 9;
        public int EventCount { get; set; }

        public int PageCount
        {
            get { return (int)Math.Ceiling((double)EventCount / PageSize); }
        }

        // nazwa wybranej kategorii (wyświetlana w nagłówku)
        public string? CategoryName { get; set; }
    }
}
