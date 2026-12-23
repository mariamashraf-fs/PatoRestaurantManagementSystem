using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.HomeRepositories
{
    public interface IHomeRepository
    {
        int GetTotalUsers();
        int GetTotalReservations();
        int GetTotalMenuItems();
        int GetTotalTables();
        int GetTotalReviews();
        int GetUnreadMessages();
        int GetActiveEvents();
        int GetPublishedBlogs();

        IEnumerable<Reservation> GetUpcomingReservations(DateTime today);
        IEnumerable<Event> GetUpcomingEvents(DateTime now);
        IEnumerable<Message> GetRecentMessages();
    }
}