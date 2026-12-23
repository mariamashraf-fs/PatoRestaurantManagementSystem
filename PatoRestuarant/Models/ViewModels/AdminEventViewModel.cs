namespace PatoRestuarant.Models.ViewModels
{
    public class AdminEventViewModel
    {
        public List<Event> Events { get; set; } = new();
        public int TotalEvents { get; set; }
        public int UpcomingEvents { get; set; }
        public int PastEvents { get; set; }
    }
}