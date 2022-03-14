using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class TaskMappingProfile : Profile
    {
        public TaskMappingProfile()
        {
            CreateMap<ProjectTask, ProjectTaskDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectTask, ProjectTaskSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectTask, ProjectTaskCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectTask, ProjectTaskUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
