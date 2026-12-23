using PatoRestuarant.Models;

namespace PatoRestuarant.Repositories.ProfileRepository
{
    public interface IProfileRepository
    {
        User? GetById(int id);
        User? GetByEmail(string e);
        bool Update(User u);
        bool Delete(User u);
    }
}