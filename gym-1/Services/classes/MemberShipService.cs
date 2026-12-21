using AutoMapper;
using gym_1.Entities;
using gym_1.Repositories.@interface;
using gym_1.Repositories.Interface;
using gym_1.Services.interfaces;
using gym_1.ViewsModels.MemberShip;

namespace gym_1.Services.classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly ImembershipRepository MemberShipRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<member> memberRepo;
        private readonly IPlanRepository planRepo;

        public MemberShipService(ImembershipRepository memberShipRepo, IMapper mapper, IGenericRepository<member> memberRepo, IPlanRepository planRepo)
        {
            this.MemberShipRepo = memberShipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default)
        {
            if(!await memberRepo.AnyAsync(m => m.Id == createMemberShip.memberId, ct)) return false;
            var plan = await planRepo.GetByIdAsync(createMemberShip.PlanId, ct);
            if(plan == null || !plan.isActive) return false;

            var startDate = createMemberShip.StartDate?? DateTime.Now;
            if(startDate < DateTime.Now) return false;
            
            var LatestEndDate = await MemberShipRepo.GetLastEndDateAsync(createMemberShip.memberId, DateTime.Now);
            if(LatestEndDate.HasValue && startDate < LatestEndDate) 
                startDate = LatestEndDate.Value;

            var membership = new MemberShip
            {
                memberId = createMemberShip.memberId,
                planId = createMemberShip.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.durationDays)
            };
            return await MemberShipRepo.AddAsync(membership, ct)> 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var memberships = await MemberShipRepo.GetMembershipsWithMemberAndPlanAsync(ct: ct);
        var memeberShipVM = mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
            return memeberShipVM;
        }

        public async Task<IEnumerable<MembersSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<MembersSelectListViewModel>>(members);

        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(p => p.isActive == true,ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);

        }
    }
}
