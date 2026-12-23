using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.MessageRepositories
{
    public interface IMessageRepository
    {
        IEnumerable<Message> GetAll();
        IEnumerable<Message> GetByUserId(int userId);
        Message? GetById(int id);
        void Add(Message message);
        void Update(Message message);
        void Delete(Message message);
    }
}
