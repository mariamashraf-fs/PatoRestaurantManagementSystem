using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;

namespace PatoRestuarant.Services.ReviewServices
{
    public interface IReviewService
    {
        ReviewsDashboardViewModel GetDashboard();
        Review? GetReview(int id);
        void ToggleApproval(int id);
        void RemoveReview(int id);

        IEnumerable<Review> GetUserReviews(int userId);
        Review? GetOwnReview(int id, int userId);
        bool UpdateOwnReview(Review review, int userId);
        bool RemoveOwnReview(int id, int userId);
    }
}
