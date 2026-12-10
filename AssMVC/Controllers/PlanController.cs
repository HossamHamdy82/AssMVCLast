using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using MVC_project.Interfaces;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            if (plans == null)
            {
                TempData["ErrorMessage"] = "No Plans Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be updated or has active memberships";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }
            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update Plan";
                return View(UpdatedPlan);
            }
            else
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken ct)
        {
            var result = await _planService.TogglePlanStatusAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to toggle Plan status";
            }
            else
            {
                TempData["SuccessMessage"] = "Plan status toggled successfully";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
