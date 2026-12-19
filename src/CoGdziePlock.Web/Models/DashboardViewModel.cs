namespace CoGdziePlock.Web.Models
{
    // Liczba wydarzeń w jednej kategorii (do tabeli na pulpicie)
    public class CategoryCount
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    // Dane dla pulpitu administratora
    public class DashboardViewModel
    {
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int UpcomingCount { get; set; }
        public int UserCount { get; set; }
        public double? AverageReviewHours { get; set; }
        public List<CategoryCount> EventsPerCategory { get; set; } = new List<CategoryCount>();
        public List<Event> OldestPending { get; set; } = new List<Event>();
    }
}
