using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Project, DataLayer.Project>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Project, ProjectDetailsDto>(MemberList.Destination).ReverseMap();

            CreateMap<Task, Task>(MemberList.Destination).ReverseMap();
            CreateMap<Task, ProjectTaskDto>(MemberList.Destination).ReverseMap();
            CreateMap<Task, ProjectTaskCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Task, ProjectTaskUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Task, ProjectTaskDto>(MemberList.Destination).ReverseMap();
        }
    }
}
