using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Models;
using PatoRestuarant.Repositories.MessageRepositories;

namespace PatoRestuarant.Services.MessageServices
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;

        public MessageService(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        public IEnumerable<Message> GetAllMessages()
        {
            return _messageRepository.GetAll();
        }

        public Message? GetMessage(int id)
        {
            return _messageRepository.GetById(id);
        }

        public void MarkAsRead(int id)
        {
            var msg = _messageRepository.GetById(id);
            if (msg != null && !msg.IsRead)
            {
                msg.IsRead = true;
                _messageRepository.Update(msg);
            }
        }

        public void MarkAsReplied(int id)
        {
            var msg = _messageRepository.GetById(id);
            if (msg != null)
            {
                msg.IsReplied = true;
                _messageRepository.Update(msg);
            }
        }

        public void RemoveMessage(int id)
        {
            var msg = _messageRepository.GetById(id);
            if (msg != null)
            {
                _messageRepository.Delete(msg);
            }
        }

        public IEnumerable<Message> GetUserMessages(int userId) => _messageRepository.GetByUserId(userId);

        public Message? GetOwnMessage(int id, int userId)
        {
            var msg = _messageRepository.GetById(id);
            if (msg == null || msg.UserId != userId) return null;
            return msg;
        }

        public bool UpdateOwnMessage(Message message, int userId)
        {
            var existing = _messageRepository.GetById(message.Id);
            if (existing == null || existing.UserId != userId) return false;

            existing.Subject = message.Subject;
            existing.MessageBody = message.MessageBody;
            existing.IsRead = false;
            existing.IsReplied = false;
            _messageRepository.Update(existing);
            return true;
        }

        public bool RemoveOwnMessage(int id, int userId)
        {
            var msg = _messageRepository.GetById(id);
            if (msg == null || msg.UserId != userId) return false;

            _messageRepository.Delete(msg);
            return true;
        }

        public void AddMessage(Message message)
        {
            _messageRepository.Add(message);
        }
    }
}
