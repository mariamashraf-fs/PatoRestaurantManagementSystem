using PatoRestuarant.Models;

namespace PatoRestuarant.Models.ViewModels
{ 
    //M2
    public class MessagesDashboardViewModel
    {
        public IEnumerable<Message> Messages { get; set; } = new List<Message>();
        public int TotalMessages { get; set; }
        public int PendingMessages { get; set; }
        public int RepliedMessages { get; set; }
    }
}