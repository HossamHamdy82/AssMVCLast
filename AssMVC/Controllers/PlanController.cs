using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssMVC.Data;

namespace AssMVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDBContext _context;
        public PlanController(GymDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var plans = _context.Plans
                                .AsNoTracking()
                                .ToList();
            return View(plans);
        }
    }
}
