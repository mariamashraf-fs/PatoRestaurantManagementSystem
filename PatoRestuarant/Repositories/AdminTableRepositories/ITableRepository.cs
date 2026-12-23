using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.AdminTableRepositories
{
    public interface ITableRepository
    {
        IEnumerable<Table> GetAll();
        Table? GetById(int id);
        void Add(Table table);
        void Update(Table table);
        void Delete(Table table);
        List<Table> GetTablesWithCapacity(int cap);
    }
}
