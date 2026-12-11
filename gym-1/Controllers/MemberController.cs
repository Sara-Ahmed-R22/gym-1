using gym_1.Entities;
using gym_1.Services.interfaces;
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
        public async Task<IActionResult> Index( CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }

        public async Task<IActionResult> Details( int id , CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
    }
}
