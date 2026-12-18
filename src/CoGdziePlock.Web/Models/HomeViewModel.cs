namespace CoGdziePlock.Web.Models
{
    // Dane dla strony głównej
    public class HomeViewModel
    {
        public List<Event> Featured { get; set; } = new List<Event>();
        public List<Event> Upcoming { get; set; } = new List<Event>();
        public int UpcomingCount { get; set; }
    }
}
