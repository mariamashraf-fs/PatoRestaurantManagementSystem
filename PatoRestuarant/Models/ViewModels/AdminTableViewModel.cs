namespace PatoRestuarant.Models.ViewModels
{
    public class AdminTableViewModel
    {
        public IEnumerable<Table> Tables { get; set; } = new List<Table>();
        public int TotalTables { get; set; }
        public int AvailableTables { get; set; }
        public int OccupiedTables { get; set; }
        public string? SearchQuery { get; set; }
    }
}
