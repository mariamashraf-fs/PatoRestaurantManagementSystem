using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Repositories.HomeRepositories;

namespace PatoRestuarant.Services.HomeServices
{
    public class HomeService : IHomeService
    {
        private readonly IHomeRepository _repository;

        public HomeService(IHomeRepository repository)
        {
            _repository = repository;
        }

        public AdminHomeViewModel GetDashboardData()
        {
            var now = DateTime.Now;
            var today = DateTime.Today;

            return new AdminHomeViewModel
            {
                TotalUsers = _repository.GetTotalUsers(),
                TotalReservations = _repository.GetTotalReservations(),
                TotalMenuItems = _repository.GetTotalMenuItems(),
                TotalTables = _repository.GetTotalTables(),
                TotalReviews = _repository.GetTotalReviews(),
                UnreadMessages = _repository.GetUnreadMessages(),
                ActiveEvents = _repository.GetActiveEvents(),
                PublishedBlogs = _repository.GetPublishedBlogs(),
                UpcomingReservations = _repository.GetUpcomingReservations(today).ToList(),
                UpcomingEvents = _repository.GetUpcomingEvents(now).ToList(),
                RecentMessages = _repository.GetRecentMessages().ToList()
            };
        }
    }
}
