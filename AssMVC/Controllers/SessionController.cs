using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_project.Abstractions;
using MVC_project.Entities;
using MVC_project.Models.Session;
using static System.Collections.Specialized.BitVector32;
using static System.Net.WebRequestMethods;

namespace MVC_project.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index()
        {
            var sessions = await _sessionService.GetAllSessionsWithTrainersAsync();
            return View(sessions);
        }

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsByIdAsync(id, ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = $"Session with ID {id} not found.";
                return NotFound();
            }
            return View(session);
        }

        public async Task<IActionResult> Create(int ? TrainerId, CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
            return View(new CreateSessionViewModel() { TrainerId = TrainerId ?? 0 , StartDate = DateTime.Now });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Invalid Data Entered try again");
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
                return View(new CreateSessionViewModel());
            }
            var result = await _sessionService.CreateSessionAsync(model, ct);
            if(result == "Cannot create session: Trainer is already assigned to a session at this time interval.")
            {
                ModelState.AddModelError("", result);
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
                return View(new CreateSessionViewModel());
            }
            else if(result == "Cannot create session: Start date must be earlier than end date.")
            {
                ModelState.AddModelError("", result);
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
                return View(new CreateSessionViewModel());
            }
            else if (result == "Session Added Successfully")
            {
                TempData["SuccessMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            else if (result == "Failed to create session")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit([FromRoute] int sessionId,CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
            return View(new EditSessionViewModel() { StartDate = DateTime.Now });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditSessionViewModel model ,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Invalid Data Entered try again");
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
                return View(new EditSessionViewModel() { StartDate = DateTime.Now });
            }
            var result = await _sessionService.EditSessionAsync(model, ct);
            if (result == "Cannot Update session: Trainer is already assigned to a session at this time interval.")
            {
                ModelState.AddModelError("", result);
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
                return View(new EditSessionViewModel() { StartDate = DateTime.Now });
            }
            else if (result == "Cannot Update session: Start date must be earlier than end date.")
            {
                ModelState.AddModelError("", result);
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
                return View(new EditSessionViewModel() { StartDate = DateTime.Now });
            }
            else if(result == "Session Updated Successfully")
            {
                TempData["SuccessMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            else if (result == "Failed to update session")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            else if(result == "Only Upcoming session can be updated")
            {
                ModelState.AddModelError("", result);
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForSelectAsync(ct), "TrainerId", "TrainerName");
                return View(new EditSessionViewModel() { StartDate = DateTime.Now });
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete([FromRoute] int Id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionByIdAsync(Id, ct);
            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int Id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(Id, ct);
            if(result == "Session not found")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            if (result == "Session deleted successfully")
            {
                TempData["SuccessMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            if(result == "Failed to delete session")
            {
                TempData["ErrorMessage"] = result;
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
