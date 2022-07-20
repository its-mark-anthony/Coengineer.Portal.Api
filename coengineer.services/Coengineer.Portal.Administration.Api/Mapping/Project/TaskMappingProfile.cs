using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using System.Linq;

namespace Coengineer.Portal.Administration.Api
{
    public class TaskMappingProfile : Profile
    {
        public TaskMappingProfile()
        {
            CreateMap<ProjectTask, ProjectTaskDto>(MemberList.Destination)
                .ForMember(
                destination => destination.ActualHours,
                opt => opt.MapFrom(source => source.TimesheetEntries.Sum(entry => entry.Hours)))
                .ReverseMap();
            CreateMap<ProjectTask, ProjectTaskSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectTask, ProjectTaskCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectTask, ProjectTaskUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectTasksCriteriaDto, ProjectTaskListCriteria>(MemberList.Destination);
        }
    }
}
