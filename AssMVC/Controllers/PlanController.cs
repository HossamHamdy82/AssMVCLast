using AssMVC.ViewModels;
using GymManagementSystem.Repositories;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }
        public IActionResult Index()
        {
            var plans = _planRepository.GetAll();
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }).ToList();

            return View(planViewModels);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            
            if (id <= 0)
                return NotFound();

            var plan = _planRepository.GetById(id);
            if (plan is null)
                return NotFound();

            
            var model = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            ViewBag.MaxDays = 365;   
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            if (id <= 0)
                return NotFound();

            var plan = _planRepository.GetById(id);
            if (plan is null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                
                model.PlanName = plan.Name;
                ViewBag.MaxDays = 365;
                return View(model);
            }

           
            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;

            var rowsAffected = _planRepository.Update(plan);
            if (rowsAffected <= 0)
            {
                ModelState.AddModelError(string.Empty, "The plan could not be updated. Please try again.");
                model.PlanName = plan.Name;
                ViewBag.MaxDays = 365;
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan updated";
            return RedirectToAction(nameof(Index));
        }
    }
}
