using AssMVC.Interfaces;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using MVC_project.Interfaces;
using AssMVC.Data;

namespace MVC_project.Repositories
{
    public class PlanRepo : GenericRepo<Plan>, IPlanRepo
    {
        private readonly GymDBContext _context;

        public PlanRepo(GymDBContext context) : base(context)
        {
            _context = context;
        }
    }
}

