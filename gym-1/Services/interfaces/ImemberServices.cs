using gym_1.ViewsModels.Member;

namespace gym_1.Services.interfaces
{
    public interface ImemberServices
    {
        Task<IEnumerable<memberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id , CancellationToken ct = default);

       
    }
}


