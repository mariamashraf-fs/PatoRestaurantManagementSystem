using PatoRestuarant.Context;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Repositories.AdminTableRepositories;
using PatoRestuarant.Models;
using PatoRestuarant.Repositories.ReservationRepositories;
namespace PatoRestuarant.Services.AdminTableServices
{
    public class TableService : ITableService
    {
        private readonly ITableRepository _tableRepository;
        private readonly IReservationRepository _reservationRepository; // Reservations

        public TableService(ITableRepository tableRepository, IReservationRepository reservationRepository)
        {
            _tableRepository = tableRepository;
            _reservationRepository = reservationRepository;
        }

        public AdminTableViewModel GetDashboard()
        {
            var tables = _tableRepository.GetAll().ToList();
            return new AdminTableViewModel
            {
                Tables = tables,
                TotalTables = tables.Count,
                AvailableTables = tables.Count(t => t.IsActive),
                OccupiedTables = tables.Count(t => !t.IsActive),
                SearchQuery = null
            };
        }

        public Table? GetTable(int id)
        {
            var table = _tableRepository.GetById(id);
            if (table != null)
            {
                table.Reservations = _reservationRepository.GetAll().Where(r => r.TableId == id).ToList();
            }
            return table;
        }

        public void CreateTable(Table table) => _tableRepository.Add(table);

        public void EditTable(Table table) => _tableRepository.Update(table);

        public void ToggleStatus(int id)
        {
            var table = _tableRepository.GetById(id);
            if (table != null)
            {
                table.IsActive = !table.IsActive;
                _tableRepository.Update(table);
            }
        }

        public void RemoveTable(int id)
        {
            var table = _tableRepository.GetById(id);
            if (table != null)
            {
                _tableRepository.Delete(table);
            }
        }
    }
}
