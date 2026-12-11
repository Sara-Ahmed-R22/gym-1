using gym_1.Entities;
using gym_1.Repositories.Interface;
using gym_1.Services.interfaces;
using gym_1.ViewsModels.Member;

namespace gym_1.Services.classes
{
    public class memberService : ImemberServices
    {
        private readonly IMemberRepository memberRepo;
        public memberService( IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<memberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            var memberVM = members.Select(M => new memberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });
            return memberVM;
        }


       public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct =default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;

            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.buildingNumber}- {member.Address.street}- {member.Address.Country}"

            };
            return memberVM;
        }
    }
}
