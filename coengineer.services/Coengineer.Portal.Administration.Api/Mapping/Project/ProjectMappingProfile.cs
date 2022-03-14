using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<Project, ProjectDto>(MemberList.Destination).ReverseMap();
            CreateMap<Project, ProjectCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Project, ProjectUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Project, ProjectDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<Project, ProjectCloneDto>(MemberList.Destination).ReverseMap();
        }
    }
}
