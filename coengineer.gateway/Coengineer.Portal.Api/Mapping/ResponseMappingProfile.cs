using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Api
{
    public class ResponseMappingProfile : Profile
    {
        public ResponseMappingProfile()
        {
            CreateMap<UserDto, UserReportDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.EmploymentStatuses,
                    opt => opt.MapFrom(source => source.IsActive))
                .ReverseMap();

            CreateMap<UserDto, TimesheetReportDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.EmploymentStatuses,
                    opt => opt.MapFrom(source => source.IsActive))
                .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
                .ForMember(
                    destination => destination.Id,
                    opt => opt.Ignore())
                .ReverseMap();

            CreateMap<UserDto, TimeoffReportDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.EmploymentStatuses,
                    opt => opt.MapFrom(source => source.IsActive))
                .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
                .ForMember(
                    destination => destination.Id,
                    opt => opt.Ignore())
                .ReverseMap();

            CreateMap<UserDto, UserReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.EmploymentStatus,
                    opt => opt.MapFrom(source => source.IsActive))
                .ReverseMap();

            CreateMap<UserDto, TimeoffReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.Id,
                    opt => opt.Ignore())
                .ForMember(
                    destination => destination.EmploymentStatus,
                    opt => opt.MapFrom(source => source.IsActive))
                .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
                .ForMember(
                    destination => destination.UserName,
                    opt => opt.MapFrom(source => source.FullName))
                .ReverseMap();

            CreateMap<UserDto, TimesheetReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.Id,
                    opt => opt.Ignore())
                .ForMember(
                    destination => destination.EmploymentStatus,
                    opt => opt.MapFrom(source => source.IsActive))
                .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
                .ForMember(
                    destination => destination.UserName,
                    opt => opt.MapFrom(source => source.FullName))
                .ReverseMap();

            CreateMap<ProjectSummaryDto, TimesheetReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.ProjectName,
                    opt => opt.MapFrom(source => source.Name))
                .ReverseMap();

            CreateMap<ProjectTaskDto, TimesheetReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.TaskName,
                    opt => opt.MapFrom(source => source.Name))
                .ReverseMap();

            CreateMap<ProjectDto, ProjectSummaryDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProcurementCreate, ProcurementCreateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectApprovalPathSaveDto, EntityModuleApprovalPathCreateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
