//using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;

namespace PatoRestuarant.Repositories.AdminTableRepositories
{
    public class TableRepository : ITableRepository
    {
        private readonly PatoDbContext _context;

        public TableRepository(PatoDbContext context)
        {
            _context = context;
        }
        public List<Table> GetTablesWithCapacity(int cap)
        {
            return _context.Tables.Where(t => t.Capacity >= cap && t.IsActive).OrderBy(t => t.Capacity).ToList();
        }
        public IEnumerable<Table> GetAll() => _context.Tables.ToList();

        public Table? GetById(int id) => _context.Tables.FirstOrDefault(t => t.Id == id);

        public void Add(Table table)
        {
            _context.Tables.Add(table);
            _context.SaveChanges();
        }

        public void Update(Table table)
        {
            _context.Tables.Update(table);
            _context.SaveChanges();
        }

        public void Delete(Table table)
        {
            _context.Tables.Remove(table);
            _context.SaveChanges();
        }
    }
}

