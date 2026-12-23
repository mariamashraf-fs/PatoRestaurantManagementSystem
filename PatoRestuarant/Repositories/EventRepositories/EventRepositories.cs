using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.EventRepositories
{
    public class EventRepository : IEventRepository
    {
        private readonly PatoDbContext _context;

        public EventRepository(PatoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Event> GetAll() => _context.Events.ToList();
        public Event? GetById(int id) => _context.Events.FirstOrDefault(e => e.Id == id);

        public void Add(Event ev)
        {
            _context.Events.Add(ev);
            _context.SaveChanges();
        }

        public void Update(Event ev)
        {
            _context.Events.Update(ev);
            _context.SaveChanges();
        }

        public void Delete(Event ev)
        {
            _context.Events.Remove(ev);
            _context.SaveChanges();
        }
    }
}
