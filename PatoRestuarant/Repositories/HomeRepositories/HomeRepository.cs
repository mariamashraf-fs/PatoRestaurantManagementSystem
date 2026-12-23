using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.HomeRepositories
{

    public class HomeRepository : IHomeRepository
    {
        private readonly PatoDbContext _context;

        public HomeRepository(PatoDbContext context)
        {
            _context = context;
        }

        public int GetTotalUsers() => _context.Users.Count();
        public int GetTotalReservations() => _context.Reservations.Count();
        public int GetTotalMenuItems() => _context.MenuItems.Count();
        public int GetTotalTables() => _context.Tables.Count();
        public int GetTotalReviews() => _context.Reviews.Count();
        public int GetUnreadMessages() => _context.Messages.Count(m => !m.IsRead);
        public int GetActiveEvents() => _context.Events.Count(e => e.IsActive);
        public int GetPublishedBlogs() => _context.Blogs.Count(b => b.IsPublished);

        public IEnumerable<Reservation> GetUpcomingReservations(DateTime today)
        {
            return _context.Reservations
                .Where(r => r.ReservationDate >= today && r.Status != ReservationStatus.Cancelled)
                .OrderBy(r => r.ReservationDate)
                .ThenBy(r => r.StartTime)
                .Take(5)
                .ToList();
        }

        public IEnumerable<Event> GetUpcomingEvents(DateTime now)
        {
            return _context.Events
                .Where(e => e.EventDate >= now && e.IsActive)
                .OrderBy(e => e.EventDate)
                .Take(5)
                .ToList();
        }

        public IEnumerable<Message> GetRecentMessages()
        {
            return _context.Messages
                .OrderByDescending(m => m.SentAt)
                .Take(5)
                .ToList();
        }
    

    }
}
