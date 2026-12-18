using AutoMapper;
using gym_1.Entities;
using gym_1.Repositories.@interface;
using gym_1.Repositories.Interface;
using gym_1.Services.interfaces;
using gym_1.ViewsModels.Member;
using GymManagement.ViewModels.Members;

namespace gym_1.Services.classes
{
    public class memberService : ImemberServices
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly ImembershipRepository membershipRepo;

        public memberService( IMemberRepository memberRepo, IMapper mapper, ImembershipRepository membershipRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.CheckEmailPhoneAsync(m => m.Email == createMember.Email)) 
            return false;

            if (await memberRepo.CheckEmailPhoneAsync(m => m.Phone == createMember.Phone)) 
            return false;

            var member = mapper.Map<member>(createMember);
           var result = await memberRepo.AddAsync(member, ct) >0;
           return result ;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member =await memberRepo.GetFirstOrDefault(m => m.Id == id, ct: ct);
            if (member is null) return false;

            var flag = await membershipRepo.AnyAsync(M =>M.memberId == id && M.EndDate > DateTime.Now ,ct);
            if (flag) return false;

            return await memberRepo.DeleteAsync(member, ct) > 0;    
        }

        public async Task<IEnumerable<memberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            var memberVM = mapper.Map<IEnumerable<memberViewModel>>(members);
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

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct:ct);
            if(member is null) return null;

            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
           var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct: ct);
            if (member is null) return false;

            if(await memberRepo.CheckEmailPhoneAsync(m => m.Email == updateMember.Email && m.Id != id))
                return false;
            if(await memberRepo.CheckEmailPhoneAsync(m => m.Phone == updateMember.Phone && m.Id != id))
                return false;
            mapper.Map(updateMember, member);
            return await memberRepo.UpdateAsync(ct) > 0;
        }
    }
}
