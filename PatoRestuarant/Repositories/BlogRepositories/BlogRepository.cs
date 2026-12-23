using PatoRestuarant.Context;
using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.BlogRepository
{
    public class BlogRepository : IBlogRepository
    {
        private readonly PatoDbContext _context;

        public BlogRepository(PatoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Blog> GetAll() => _context.Blogs.ToList();
        public Blog? GetById(int id) => _context.Blogs.FirstOrDefault(b => b.Id == id);

        public void Add(Blog blog)
        {
            _context.Blogs.Add(blog);
            _context.SaveChanges();
        }

        public void Update(Blog blog)
        {
            _context.Blogs.Update(blog);
            _context.SaveChanges();
        }

        public void Delete(Blog blog)
        {
            _context.Blogs.Remove(blog);
            _context.SaveChanges();
        }
    }
}
