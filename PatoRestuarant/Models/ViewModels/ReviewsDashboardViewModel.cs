namespace PatoRestuarant.Models.ViewModels
{
    //M2
    public class ReviewsDashboardViewModel
    {
        public IEnumerable<Review> Reviews { get; set; } = new List<Review>();
        public int TotalReviews { get; set; }
        public int PendingReviews { get; set; }
        public double AverageRating { get; set; }
    }
}