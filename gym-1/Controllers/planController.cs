using gym_1.Context;
using gym_1.Repositories.Classes;
using gym_1.Repositories.@interface;
using gym_1.Repositories.Interface;
using gym_1.ViewsModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gym_1.Controllers
{
    public class planController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly ImembershipRepository membershipRepo;

        public planController(IPlanRepository planRepo, ImembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();

            var planVM = plans.Select(p => new planViewModel
            {
                Id = p.Id,
                name = p.name,
                description = p.description,
                price = p.price,
                durationDays = p.durationDays,
                isActive = p.isActive
            });
            return View(planVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan == null || !plan.isActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasMembership = await membershipRepo.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if(hasMembership)
            { return RedirectToAction(nameof(Index)); }
            EditPlanViewModel planVM = new EditPlanViewModel()
            {
             
                name = plan.name,
                description = plan.description,
                price = plan.price,
                durationDays = plan.durationDays
            };
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct )
        {
            var planDb = await planRepo.GetByIdAsync(id);
            if (planDb == null || !planDb.isActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasMembership = await membershipRepo.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership)
            { return RedirectToAction(nameof(Index)); }
             planDb.price = plan.price;
             planDb.durationDays = plan.durationDays;
             planDb.description = plan.description;
            planDb.UpdatedAt = DateTime.Now;
            var result = await planRepo.UpdateAsync(ct);
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            return View(plan);
              

        }
    }
}
