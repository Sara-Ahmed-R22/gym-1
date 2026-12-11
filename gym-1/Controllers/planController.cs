using gym_1.Context;
using gym_1.Repositories.Classes;
using gym_1.Repositories.@interface;
using gym_1.Repositories.Interface;
using gym_1.Services.interfaces;
using gym_1.ViewsModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gym_1.Controllers
{
    public class planController : Controller
    {
      private readonly IPlanServices planServices;
        public planController(IPlanServices planServices)
        {
            this.planServices = planServices;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
         var planVM = await planServices.GetAllPlansAsync(ct);
            return View(planVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
          var planVM = await planServices.GetPlanToUpdateAsync(id, ct);
            if (planVM == null)
            {
                TempData["ErrorMessage"] = "Plan can not be updated.";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct )
        {
           if(!ModelState.IsValid) return View(plan);
           var result = await planServices.UpdatePlanAsync(id, plan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
                return View(plan);
            }

        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await planServices.TogglePlanStatusAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status changed successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change plan status.";
            }  
            return RedirectToAction(nameof(Index));
        }
    }
}
