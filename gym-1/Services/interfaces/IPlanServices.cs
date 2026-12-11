using gym_1.ViewsModels.Plan;

namespace gym_1.Services.interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<planViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task <bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default);
        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);
       


    }
}
