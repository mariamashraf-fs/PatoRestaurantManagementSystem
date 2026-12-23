using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.ReservationRepositories
{
    public interface IReservationRepository
    {
        IEnumerable<Reservation> GetAll();
        Reservation? GetById(int id);
        public void Delete(Reservation reservation);

        IEnumerable<Reservation> GetByUserId(int userId);

        void Add(Reservation reservation);
        void Update(Reservation reservation);

    }
}
