using PatoRestuarant.Models;

namespace PatoRestuarant.Services.EvantServices
{
    public interface IEventService
    {
        IEnumerable<Event> GetAllEvents();
        Event? GetEvent(int id);
        void CreateEvent(Event ev);
        void EditEvent(Event ev);
        void ToggleStatus(int id);
        void RemoveEvent(int id);
    }
}
