using PatoRestuarant.Models;

namespace PatoRestuarant.Services.MessageServices
{
    public interface IMessageService
    {
        IEnumerable<Message> GetAllMessages();
        Message? GetMessage(int id);
        void MarkAsRead(int id);
        void MarkAsReplied(int id);
        void RemoveMessage(int id);

        IEnumerable<Message> GetUserMessages(int userId);
        Message? GetOwnMessage(int id, int userId);
        bool UpdateOwnMessage(Message message, int userId);
        bool RemoveOwnMessage(int id, int userId);
        void AddMessage(Message message);
    }
}
