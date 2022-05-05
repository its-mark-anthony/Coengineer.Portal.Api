using System.Linq;
using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;
using NodaTime;
using System;

namespace Coengineer.Portal.Administration.Api
{
    public class TimesheetMappingProfile : Profile
    {
        public TimesheetMappingProfile()
        {
            // Command Model and Queries Mappings
            CreateMap<TimesheetSaveDto, TimesheetSaveCommandModel>(MemberList.Destination);
            CreateMap<TimesheetSaveDailyDto, TimesheetSaveDailyModel>(MemberList.Destination);
            CreateMap<TimesheetSaveEntryDto, TimesheetSaveEntryModel>(MemberList.Destination);
            CreateMap<TimesheetsCriteriaDto, TimesheetListCriteria>(MemberList.Destination);
            CreateMap<TimesheetOverduesCriteriaDto, TimesheetOverduesCriteria>(MemberList.Destination);

            CreateMap<TaskActualHours, TaskActualHoursDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetDto, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntryDto, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetStatusCriteriaDto, TimesheetStatusMonthCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.Date,
                    opt => opt.MapFrom(source => source.Date ?? Instant.FromDateTimeOffset(DateTimeOffset.Now)));
        }
    }
}
