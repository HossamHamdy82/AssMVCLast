using Microsoft.AspNetCore.Mvc;
using MVC_project.Abstractions;
using MVC_project.Models.trainerViewModels;

namespace MVC_project.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var trainerDetails = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainerDetails == null)
            {
                return NotFound();
            }
            return View(trainerDetails);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Failed to create trainer, or a trainer with the same email or phone number already exists.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerForUpdateAsync(id, ct);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "The email or phone number is already in use.");
                TempData["ErrorMessage"] = "Failed to update trainer, or a trainer with the same email or phone number already exists.";
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainerDetails = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainerDetails == null)
            {
                return NotFound();
            }
            return View(trainerDetails);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete trainer or he has future sessions.";
            }
            else
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
