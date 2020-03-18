using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Timesheet, TimesheetCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryCreateDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.Timesheet, TimesheetUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.Timesheet, DataLayer.Timesheet>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDaily>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntry>(MemberList.Destination).ReverseMap();
        }
    }
}
