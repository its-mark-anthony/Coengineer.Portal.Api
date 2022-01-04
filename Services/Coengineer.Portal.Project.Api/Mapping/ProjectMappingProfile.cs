using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Project.Api
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<DataLayer.Project, ProjectDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectCloneDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.ProjectDurationMonth, ProjectDurationMonthDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.ProjectDurationMonth, ProjectDurationMonthCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.ProjectDurationMonth, ProjectDurationMonthUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
