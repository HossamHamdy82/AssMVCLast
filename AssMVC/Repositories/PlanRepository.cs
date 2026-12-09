using AssMVC.Data;
using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDBContext _dbContext;

        
        public PlanRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Plan> GetAll()
        {
           
            return _dbContext.Plans
                             .AsNoTracking()
                             .ToList();
        }

        public Plan? GetById(int id)
        {
            
            return _dbContext.Plans.Find(id);
        }

        public int Update(Plan plan)
        {
            _dbContext.Plans.Update(plan);
            return _dbContext.SaveChanges();
        }
    }
}
