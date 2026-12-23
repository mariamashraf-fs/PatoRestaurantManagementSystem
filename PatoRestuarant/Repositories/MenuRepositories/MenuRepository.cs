using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.MenuRepositories
{

    public class MenuRepository : IMenuRepository
    {
        private readonly PatoDbContext _context;

        public MenuRepository(PatoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<MenuItem> GetAll()
        {
            return _context.MenuItems.Include(m => m.Category).ToList();
        }
        public List<IGrouping<string, MenuItem>> GetAlMenu()
        {
            return _context.MenuItems
                .Include(m => m.Category)
                .Where(x => x.Category != null && x.Category.DisplayOrder <= 6)
                .GroupBy(x => x.Category!.Name)
                .ToList();
        }
        public MenuItem? GetById(int id)
        {
            return _context.MenuItems.Include(m => m.Category).FirstOrDefault(m => m.Id == id);
        }

        public void Add(MenuItem menuItem)
        {
            _context.MenuItems.Add(menuItem);
            _context.SaveChanges();
        }

        public void Update(MenuItem menuItem)
        {
            _context.MenuItems.Update(menuItem);
            _context.SaveChanges();
        }

        public void Delete(MenuItem menuItem)
        {
            _context.MenuItems.Remove(menuItem);
            _context.SaveChanges();
        }
    }
}
