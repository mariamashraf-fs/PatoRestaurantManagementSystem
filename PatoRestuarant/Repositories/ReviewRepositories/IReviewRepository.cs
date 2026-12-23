using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.ReviewRepositories
{
    public interface IReviewRepository
    {
        IEnumerable<Review> GetAll();
        IEnumerable<Review> GetByUserId(int userId);
        Review? GetById(int id);
        void Update(Review review);
        void Delete(Review review);
    }
}
