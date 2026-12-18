using gym_1.ViewsModels.Member;
using GymManagement.ViewModels.Members;

namespace gym_1.Services.interfaces
{
    public interface ImemberServices
    {
        Task<IEnumerable<memberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id , CancellationToken ct = default);
        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel updateMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}


