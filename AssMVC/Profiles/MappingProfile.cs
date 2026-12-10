using AssMVC.ViewModels.Member;
using AutoMapper;
using GymManagementSystem.Models;
using MVC_project.Models;

namespace AssMVC.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
        }
    

        private void MemberMapping()
        {
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))

                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Email))

                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DateOfBirth.ToString("dd/MM/yyyy")))

                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))

                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() == null ? null
                            : src.Memberships.FirstOrDefault()!.Plan.Name))

                .ForMember(dest => dest.MemberShipStatus,
                    opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() == null ? null
                            : src.Memberships.FirstOrDefault()!.Status.ToString()))

                .ForMember(dest => dest.MemberShipStartDate,
                    opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() == null ? null
                            : src.Memberships.FirstOrDefault()!.StartDate.ToString("dd/MM/yyyy")))

                .ForMember(dest => dest.MemberShipEndDate,
                    opt => opt.MapFrom(src => src.Memberships.FirstOrDefault() == null ? null
                            : src.Memberships.FirstOrDefault()!.EndDate.ToString("dd/MM/yyyy")));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNo,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
        }
    }
}
