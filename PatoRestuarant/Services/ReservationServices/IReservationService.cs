using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;

namespace PatoRestuarant.Services.ReservationServices
{
    public interface IReservationService
    {
        IEnumerable<Reservation> GetAllReservations();
        Reservation? GetReservation(int id);
        void ChangeStatus(Reservation res, ReservationStatus status);
        void EditReservation(Reservation reservation);
        void RemoveReservation(int id);
        IEnumerable<Reservation> GetActiveUserReservations(int userId);
        IEnumerable<Reservation> GetUserReservationHistory(int userId);
        bool CancelUserReservation(int reservationId, int userId);
        bool ReorderReservation(int reservationId, int userId);
        void AddReservation(Reservation reservation);
        ConfirmReservationViewModel GetAvailableTables(Reservation res);
        Reservation? GetReservationForEdit(int id, int userId);
        bool UpdateReservation(EditReservationViewModel model, int userId);
    }
}