using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.ReservationRepositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly PatoDbContext _context;

        public ReservationRepository(PatoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Reservation> GetAll()
        {
            return _context.Reservations
                           .Include(r => r.Table)
                           .Include(r => r.User)
                           .OrderByDescending(r => r.CreatedAt)
                           .ToList();
        }

        public Reservation? GetById(int id)
        {
            return _context.Reservations.FirstOrDefault(r => r.Id == id);
        }

        public void Add(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            _context.SaveChanges();
        }

        public void Update(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            _context.SaveChanges();
        }

        public void Delete(Reservation reservation)
        {
            _context.Reservations.Remove(reservation);
            _context.SaveChanges();
        }

        public IEnumerable<Reservation> GetByUserId(int userId)
        {
            return _context.Reservations
                           .Include(r => r.Table)
                           .Where(r => r.UserId == userId)
                           .OrderByDescending(r => r.CreatedAt)
                           .ToList();
        }
    }
}
