using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
                opt => opt.MapFrom(source => source.TimesheetEntries.Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))))
                .ReverseMap();

            CreateMap<ProjectTasksCriteriaDto, ProjectTaskListCriteria>(MemberList.Destination);
        }
    }
}
