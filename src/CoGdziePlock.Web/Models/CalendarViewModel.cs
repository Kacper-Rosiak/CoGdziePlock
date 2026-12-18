namespace CoGdziePlock.Web.Models
{
    // Jeden dzień w siatce kalendarza
    public class CalendarDay
    {
        public DateTime Date { get; set; }
        public bool IsCurrentMonth { get; set; }
        public bool IsToday { get; set; }
        public bool IsSelected { get; set; }
        public int EventCount { get; set; }
    }

    // Dane dla strony z kalendarzem
    public class CalendarViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public DateTime? SelectedDay { get; set; }
        public List<CalendarDay> Days { get; set; } = new List<CalendarDay>();
        public List<Event> Events { get; set; } = new List<Event>();
    }
}
