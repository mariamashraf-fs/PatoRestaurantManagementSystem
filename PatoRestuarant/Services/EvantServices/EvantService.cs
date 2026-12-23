using PatoRestuarant.Models;
using PatoRestuarant.Repositories.EventRepositories;

namespace PatoRestuarant.Services.EvantServices
{

    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;

        public EventService(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public IEnumerable<Event> GetAllEvents() => _eventRepository.GetAll();
        public Event? GetEvent(int id) => _eventRepository.GetById(id);

        public void CreateEvent(Event ev) => _eventRepository.Add(ev);
        public void EditEvent(Event ev) => _eventRepository.Update(ev);

        public void ToggleStatus(int id)
        {
            var ev = _eventRepository.GetById(id);
            if (ev != null)
            {
                ev.IsActive = !ev.IsActive;
                _eventRepository.Update(ev);
            }
        }

        public void RemoveEvent(int id)
        {
            var ev = _eventRepository.GetById(id);
            if (ev != null)
            {
                _eventRepository.Delete(ev);
            }
        }
    }
}
