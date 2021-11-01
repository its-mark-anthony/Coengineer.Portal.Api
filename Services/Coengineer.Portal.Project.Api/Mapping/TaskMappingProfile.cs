using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Api
{
    public class TaskMappingProfile : Profile
    {
        public TaskMappingProfile()
        {
            CreateMap<Task, ProjectTaskDto>(MemberList.Destination).ReverseMap();
            CreateMap<Task, ProjectTaskSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<Task, ProjectTaskCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Task, ProjectTaskUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
