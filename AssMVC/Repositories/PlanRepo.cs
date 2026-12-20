using MVC_project.Entities;
using Microsoft.EntityFrameworkCore;
using MVC_project.Abstractions;
using GymManagementSystem.Models;

namespace MVC_project.Repositories
{
    public class PlanRepo : GenericRepo<Plan>, IPlanRepo
    {
        private readonly AppDBContext _context;

        public PlanRepo(AppDBContext context) : base(context)
        {
            _context = context;
        }
    }
}

        