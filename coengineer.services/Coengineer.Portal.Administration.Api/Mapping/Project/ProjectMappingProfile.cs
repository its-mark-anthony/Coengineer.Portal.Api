using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<Project, ProjectDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectsCriteriaDto, ProjectListCriteria>(MemberList.Destination);

            CreateMap<ProjectCreateDto, ProjectCreateCommandModel>(MemberList.Destination);
            CreateMap<ProjectUpdateDto, ProjectUpdateCommandModel>(MemberList.Destination);
            CreateMap<ProjectCloneDto, ProjectCloneCommandModel>(MemberList.Destination);

            CreateMap<ProjectPatchDto, Project>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
