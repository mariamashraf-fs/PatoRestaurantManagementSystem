using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.ReviewRepositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly PatoDbContext _context;

        public ReviewRepository(PatoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Review> GetAll()
        {
            return _context.Reviews
                           .Include(r => r.User)
                           .OrderByDescending(r => r.ReviewDate)
                           .ToList();
        }

        public IEnumerable<Review> GetByUserId(int userId)
        {
            return _context.Reviews
                           .Include(r => r.User)
                           .Where(r => r.UserId == userId)
                           .OrderByDescending(r => r.ReviewDate)
                           .ToList();
        }

        public Review? GetById(int id)
        {
            return _context.Reviews
                           .Include(r => r.User)
                           .FirstOrDefault(r => r.Id == id);
        }

        public void Update(Review review)
        {
            _context.Reviews.Update(review);
            _context.SaveChanges();
        }

        public void Delete(Review review)
        {
            _context.Reviews.Remove(review);
            _context.SaveChanges();
        }
    }
}
