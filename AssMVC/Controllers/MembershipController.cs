using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_project.Abstractions;
using MVC_project.Models;

namespace MVC_project.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await _membershipService.GetMembershipsAsync(ct);
            return View(memberships);
        }

        private async Task Populate(CancellationToken ct = default)
        {
            var members = new SelectList(await _membershipService.GetMembersForSelectAsync(ct), "Id", "Name");
            var plans = new SelectList(await _membershipService.GetPlansForSelectAsync(ct), "Id", "Name");
            ViewBag.Members = members;
            ViewBag.Plans = plans; 
        }

        public async Task<IActionResult> Create(int ? memberId, CancellationToken ct = default)
        {
            await Populate(ct);
            return View(new CreateMemberShipViewModel() { MemberId = memberId ?? 0 , StartDate = DateTime.Now });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMemberShipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Failed to create membership. Please check the details and try again.");
            }
            await Populate(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int membershipId, CancellationToken ct = default)
        {
            var result = await _membershipService.CancelMemberShipAsync(membershipId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
