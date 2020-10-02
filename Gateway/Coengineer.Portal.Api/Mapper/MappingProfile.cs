using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Api
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UserDto, UserReportDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.EmploymentStatus,
                    opt => opt.MapFrom(source => source.Status))
                .ReverseMap();

            CreateMap<UserDto, TimesheetReportDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.EmploymentStatus,
                    opt => opt.MapFrom(source => source.Status))
                .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
                .ForMember(
                    destination => destination.Id,
                    opt => opt.Ignore())
                .ReverseMap();

            CreateMap<UserDto, TimeoffReportDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.EmploymentStatus,
                    opt => opt.MapFrom(source => source.Status))
                .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
                .ForMember(
                    destination => destination.Id,
                    opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
