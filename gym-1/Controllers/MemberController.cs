using gym_1.Entities;
using gym_1.Services.interfaces;
using GymManagement.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace gym_1.Controllers
{
    public class MemberController : Controller
    {
        private readonly ImemberServices memberService;

        public MemberController(ImemberServices memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(newMember);
            }
            var result = memberService.AddAsync(newMember, ct);
            if (!result.Result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "member created successfully.";

            return RedirectToAction(nameof(Index));

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberToUpdateAsync(id, ct);
            if (memberVM is null)
            {
                TempData["ErrorMessage"] = "member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedMember);
            }
            var result = await memberService.UpdateMemberAsync(id, updatedMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member");
                return View(updatedMember);
            }
            TempData["SuccessMessage"] = "member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if (memberVM is null)
            {
                TempData["ErrorMessage"] = "member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "member deleted successfully.";

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
