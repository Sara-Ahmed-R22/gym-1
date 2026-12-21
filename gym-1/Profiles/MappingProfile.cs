using AutoMapper;
using gym_1.Entities;
using gym_1.ViewsModels.Member;
using gym_1.ViewsModels.MemberShip;
using GymManagement.ViewModels.Members;

namespace gym_1.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile(){
            memebermapping();
            membershipmapping();
        }
        private void memebermapping()
        {
            CreateMap<member, memberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
            CreateMap<CreateMemberViewModel, member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    buildingNumber = src.BuildingNumber,
                    street = src.Street,
                    Country = src.City
                })
                );
            CreateMap<member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.buildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.Country));

            CreateMap<UpdateMemberViewModel, member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S,D) =>
                {
               
                D.Address.buildingNumber = S.BuildingNumber;
                D.Address.street = S.Street;
                D.Address.Country = S.City;
                    D.UpdatedAt = DateTime.Now;
                });
        }

        private void membershipmapping()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.plan.name));

            CreateMap<member, MembersSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

        }
    }
   
}

