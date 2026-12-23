namespace PatoRestuarant.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Event> Events { get; set; } = new();
        public List<Blog> Blogs { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
        public Review NewReview { get; set; } = new();
        public Reservation reservation { get; set; } = new();
    }
}