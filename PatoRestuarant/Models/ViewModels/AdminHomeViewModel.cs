namespace PatoRestuarant.Models.ViewModels
{
    public class AdminHomeViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalReservations { get; set; }
        public int TotalMenuItems { get; set; }
        public int TotalTables { get; set; }
        public int TotalReviews { get; set; }
        public int UnreadMessages { get; set; }
        public int ActiveEvents { get; set; }
        public int PublishedBlogs { get; set; }

        public List<Reservation> UpcomingReservations { get; set; }
            = new List<Reservation>();

        public List<Event> UpcomingEvents { get; set; }
            = new List<Event>();

        public List<Message> RecentMessages { get; set; }
            = new List<Message>();
    }
}
