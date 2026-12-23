using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Repositories.ReviewRepositories;

namespace PatoRestuarant.Services.ReviewServices
{

    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public ReviewsDashboardViewModel GetDashboard()
        {
            var reviews = _reviewRepository.GetAll().ToList();

            return new ReviewsDashboardViewModel
            {
                Reviews = reviews,
                TotalReviews = reviews.Count,
                PendingReviews = reviews.Count(r => !r.IsApproved),
                AverageRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 1) : 0
            };
        }

        public Review? GetReview(int id) => _reviewRepository.GetById(id);

        public void ToggleApproval(int id)
        {
            var review = _reviewRepository.GetById(id);
            if (review != null)
            {
                review.IsApproved = !review.IsApproved;
                _reviewRepository.Update(review);
            }
        }

        public void RemoveReview(int id)
        {
            var review = _reviewRepository.GetById(id);
            if (review != null)
            {
                _reviewRepository.Delete(review);
            }
        }

        public IEnumerable<Review> GetUserReviews(int userId) => _reviewRepository.GetByUserId(userId);

        public Review? GetOwnReview(int id, int userId)
        {
            var review = _reviewRepository.GetById(id);
            if (review == null || review.UserId != userId) return null;
            return review;
        }

        public bool UpdateOwnReview(Review review, int userId)
        {
            var existing = _reviewRepository.GetById(review.Id);
            if (existing == null || existing.UserId != userId) return false;

            existing.Rating = review.Rating;
            existing.Comment = review.Comment;
            existing.IsApproved = false;
            _reviewRepository.Update(existing);
            return true;
        }

        public bool RemoveOwnReview(int id, int userId)
        {
            var review = _reviewRepository.GetById(id);
            if (review == null || review.UserId != userId) return false;

            _reviewRepository.Delete(review);
            return true;
        }
    }
}
