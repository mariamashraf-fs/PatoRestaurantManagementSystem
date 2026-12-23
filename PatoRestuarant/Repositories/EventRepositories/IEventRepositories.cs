using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.EventRepositories
{
    public interface IEventRepository
    {
        IEnumerable<Event> GetAll();
        Event? GetById(int id);
        void Add(Event ev);
        void Update(Event ev);
        void Delete(Event ev);
    }
}
