namespace PatoRestuarant.Models.ViewModels
{
    public class ConfirmReservationViewModel
    {
        public Reservation Reservation { get; set; } = new();
        public List<Table> Tables { get; set; } = new();
        public int? selectedTable { get; set; }
    }
}