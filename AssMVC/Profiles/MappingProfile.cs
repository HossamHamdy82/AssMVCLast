using AssMVC.ViewModels.Member;
using AutoMapper;
using GymManagementSystem.Models;
using MVC_project.Entities;
using MVC_project.Models;
using MVC_project.Models.Session;
using MVC_project.Models.trainerViewModels;
namespace MVC_project.Profiles
{
    public class mappingProfile : Profile
    {
        public mappingProfile()
        {
            MemberMapping();
            MembershipMapping();
            TrainerMapping();
            PlanMapping();
            SessionMapping();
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

            CreateMap<Member, MemberSelectViewModel>();   
        }

        private void MembershipMapping()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberShipId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name));
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, IndexViewModel>()
                    .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                    .ForMember(dest => dest.Specialities, opt => opt.MapFrom(src => src.Specialties.ToString()))
                    .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                            $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<Trainer, DetailsViewModel>()
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Specialities, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("dd/MM/yyyy")))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString("dd/MM/yyyy")));

            CreateMap<CreateViewModel, Trainer>()
                        .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                        .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                        .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                        {
                            BuildingNumber = src.BuildingNumber,
                            Street = src.Street,
                            City = src.City
                        }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Specialties))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Speciality))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

        }

        private void PlanMapping()
        {
            CreateMap<Plan, PlanSelectViewModel>();
        }

        private void SessionMapping()
        {
            CreateMap<Session, SessionsViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Capacity, opt => opt.MapFrom(src => src.Capacity));

            CreateMap<Session, SessionDetailsViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.EndDate))
                .ForMember(dest => dest.Capacity, opt => opt.MapFrom(src => src.Capacity))
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.EndDate - src.StartDate));

            CreateMap<Trainer, TrainerSelectViewModel>()
                .ForMember(dest => dest.TrainerId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Name));

            CreateMap<Session, EditSessionViewModel>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate));

            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate));

            CreateMap<EditSessionViewModel, Session>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate));
        }
    }
}
