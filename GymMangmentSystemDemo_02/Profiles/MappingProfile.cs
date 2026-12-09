using AutoMapper;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.ViewModels.MemberViewModels;

namespace GymMangmentSystemDemo_02.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            NewMethod();

        }

        private void NewMethod()
        {
            CreateMap<Member, MemberViewModel>();
            ///
            CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber} {src.Address.Street}, {src.Address.City}"))
            .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberSupscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
            .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.MemberSupscriptions.Any() ? src.MemberSupscriptions.First().StartDate.ToShortDateString() : null))
            .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.MemberSupscriptions.Any() ? src.MemberSupscriptions.First().EndDate.ToShortDateString() : null))
            .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberSupscriptions.Any() ? src.MemberSupscriptions.First().Status : null));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street,
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
       .AfterMap((src, dest) =>
       {
           dest.Address.City = src.City;
           dest.Address.BuildingNumber = src.BuildingNumber;
           dest.Address.Street = src.Street;

       });

        }
    }
}
