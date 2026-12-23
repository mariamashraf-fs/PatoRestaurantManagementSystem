using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.MessageRepositories
{

    public class MessageRepository : IMessageRepository
    {
        private readonly PatoDbContext _context;

        public MessageRepository(PatoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Message> GetAll()
        {
            return _context.Messages.OrderByDescending(m => m.SentAt).ToList();
        }

        public IEnumerable<Message> GetByUserId(int userId)
        {
            return _context.Messages
                           .Where(m => m.UserId == userId)
                           .OrderByDescending(m => m.SentAt)
                           .ToList();
        }

        public Message? GetById(int id)
        {
            return _context.Messages.FirstOrDefault(m => m.Id == id);
        }

        public void Add(Message message)
        {
            _context.Messages.Add(message);
            _context.SaveChanges();
        }

        public void Update(Message message)
        {
            _context.Messages.Update(message);
            _context.SaveChanges();
        }

        public void Delete(Message message)
        {
            _context.Messages.Remove(message);
            _context.SaveChanges();
        }
    }
}
