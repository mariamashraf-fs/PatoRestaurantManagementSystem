using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.UserRepositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PatoDbContext _context;

        public UserRepository(PatoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<User> GetAll() => _context.Users.ToList();

        public User? GetById(int id) => _context.Users
            .Include(u => u.Reservations)
            .Include(u => u.Reviews)
            .Include(u => u.Messages)
            .FirstOrDefault(u => u.Id == id);

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public void Delete(User user)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
        public User? GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }
    }
}
