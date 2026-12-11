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
    }
}
