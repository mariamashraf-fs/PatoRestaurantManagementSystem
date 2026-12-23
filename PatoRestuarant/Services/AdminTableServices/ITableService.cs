using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;

namespace PatoRestuarant.Services.AdminTableServices
{
    public interface ITableService
    {
        AdminTableViewModel GetDashboard();
        Table? GetTable(int id);
        void CreateTable(Table table);
        void EditTable(Table table);
        void ToggleStatus(int id);
        void RemoveTable(int id);
    }
}
