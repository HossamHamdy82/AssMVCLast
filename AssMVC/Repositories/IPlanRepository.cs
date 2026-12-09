using GymManagementSystem.Models;

namespace GymManagementSystem.Repositories
{
    
    public interface IPlanRepository
    {
        IEnumerable<Plan> GetAll();
        Plan? GetById(int id);
        int Update(Plan plan);
    }
}
