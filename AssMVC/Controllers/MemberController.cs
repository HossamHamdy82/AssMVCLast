using Microsoft.AspNetCore.Mvc;
using MVC_project.Abstractions;
using MVC_project.Models;

namespace AssMVC.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllMembersAsync();
            return View(members);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel member, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }
            var result = await _memberService.CreateMemberAsync(member, ct);
            if (result == false)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member. Member with the same email or phone number already exists.");
                return View(member);
            }
            TempData["SuccessMessage"] = "Member created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MemberDetails([FromRoute] int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }

        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberForUpdateByIdAsync(id, ct);
            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }


        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel member, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }
            var result = await _memberService.UpdateMemberAsync(id, member, ct);
            if (result == false)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member. Member with the same email or phone number already exists.");
                return View(member);
            }
            TempData["SuccessMessage"] = "Member updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (result == false)
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Member deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
