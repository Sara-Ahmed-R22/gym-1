using gym_1.Repositories.@interface;
using gym_1.Repositories.Interface;
using gym_1.Services.interfaces;
using gym_1.ViewsModels.Plan;

namespace gym_1.Services.classes
{
    public class PlanService : IPlanServices
    {
        private readonly IPlanRepository planRepo;
        private readonly ImembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo, ImembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        
        public async Task<IEnumerable<planViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(null, ct);

            var planVM = plans.Select(p => new planViewModel
            {
                Id = p.Id,
                name = p.name,
                description = p.description,
                price = p.price,
                durationDays = p.durationDays,
                isActive = p.isActive
            });
            return planVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan == null || !plan.isActive) return null;

            var hasMembership = await membershipRepo.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership) return null;

            EditPlanViewModel planVM = new EditPlanViewModel()
            {

                name = plan.name,
                description = plan.description,
                price = plan.price,
                durationDays = plan.durationDays
            };
            return planVM;
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDb = await planRepo.GetByIdAsync(id);
            if (planDb == null || !planDb.isActive) return false;

            var hasMembership = await membershipRepo.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership) return false;

            planDb.price = plan.price;
            planDb.durationDays = plan.durationDays;
            planDb.description = plan.description;
            planDb.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0) return true;
            return false;

        }

        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var planDb = await planRepo.GetByIdAsync(id, ct);
            if (planDb == null) return false;
            var hasMembership = await membershipRepo.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership) return false;

            planDb.isActive = !planDb.isActive;
            planDb.UpdatedAt = DateTime.Now;
            return await planRepo.UpdateAsync(ct) >0;
            
        }
    }
}
