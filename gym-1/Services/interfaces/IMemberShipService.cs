using gym_1.ViewsModels.MemberShip;

namespace gym_1.Services.interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MembersSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync (CreateMemberShipViewModel createMemberShip,CancellationToken ct = default);


    }
}
