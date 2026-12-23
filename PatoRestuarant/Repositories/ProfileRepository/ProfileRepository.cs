using PatoRestuarant.Repositories.ProfileRepository;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Models;
using PatoRestuarant.Context;

namespace PatoRestuarant.Repositories.ProfileRepository
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly PatoDbContext _context;

        public ProfileRepository(PatoDbContext context)
        {
            _context = context;
        }

        public User? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }

        public User? GetByEmail(string e)
        {
            return _context.Users.FirstOrDefault(u => u.Email == e);
        }

        public bool Update(User u)
        {
            var user = _context.Users.FirstOrDefault(user => user.Id == u.Id);
            if (user != null)
            {
                user.FullName = u.FullName;
                user.Email = u.Email;
                user.PasswordHash = u.PasswordHash;
                user.PhoneNumber = u.PhoneNumber;
                user.Role = u.Role;
                _context.Users.Update(user);
                _context.SaveChanges();
            }
            return false;
        }

        public bool Delete(User u)
        {
            var user = _context.Users.FirstOrDefault(user => user.Id == u.Id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}