using gym_1.Services.interfaces;
using gym_1.ViewsModels.MemberShip;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gym_1.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await memberShipService.GetAllMemberShipAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members =new SelectList(await memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShip , CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
             var result = await memberShipService.CreateMemberShipAsync(createMemberShip, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Failed to create membership.");
            }
            return View(createMemberShip);
        }
    }
}
