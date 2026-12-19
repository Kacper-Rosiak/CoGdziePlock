namespace CoGdziePlock.Web.Infrastructure
{
    // Wynik przesyłania pliku na serwer
    public class FileSendResult
    {
        public string? Name { get; set; }
        public bool Success { get; set; }
        public string? Error { get; set; }
    }
}
