using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Project.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Project, ProjectDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectDetailsDto>(MemberList.Destination).ReverseMap();
        }
    }
}
