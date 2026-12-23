using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.BlogRepository
{
    public interface IBlogRepository
    {
        IEnumerable<Blog> GetAll();
        Blog? GetById(int id);
        void Add(Blog blog);
        void Update(Blog blog);
        void Delete(Blog blog);
    }
}
