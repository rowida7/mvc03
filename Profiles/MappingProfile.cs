using AutoMapper;
using mvc03.Entities;
using mvc03.ViewModels.Member;
using mvc03.ViewModels.Plan;
using mvc03.ViewModels.Trainer;

namespace mvc03.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Member Mapping

            //    Address = $"{member.Address?.Building_Number}-{member.Address?.Street}-{member.Address?.City}" ?? "No Asigned Address" ,
            //    PlanName = member.Memberships.FirstOrDefault()?.Plan?.Name,
            //    StartDate = member.,
            //    EndDate = member.Memberships.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    Status = member.Memberships.FirstOrDefault()?.Status

            CreateMap<Member, MemberViewModel>();
            CreateMap<Member, DetailsViewModel>()
                .ForMember(dest => dest.Address, op => op.MapFrom(src => $"{src.Address.Building_Number}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.PlanName, op => op.MapFrom(src => src.Memberships.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.StartDate, op => op.MapFrom(src => src.Memberships.Any() ? src.Memberships.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.EndDate, op => op.MapFrom(src => src.Memberships.Any() ? src.Memberships.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.StartDate, op => op.MapFrom(src => src.Memberships.Any() ? src.Memberships.First().Status : null));
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>().ReverseMap();

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    City = src.City,
                    Street = src.Street,
                    Building_Number = src.BuildingNumber
                }));

            #endregion

            #region Trainer Mapping
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.Building_Number}-{src.Address.Street}-{src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
               .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.Building_Number}-{src.Address.Street}-{src.Address.City}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    City = src.City,
                    Street = src.Street,
                    Building_Number = src.Building_Number
                }));

            //CreateMap<Trainer, TrainerToUpdateViewModel>();
            //CreateMap<TrainerToUpdateViewModel, Trainer>();
            #endregion


        }
    }
}
