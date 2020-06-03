using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Timesheet, DataLayer.Timesheet>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetSaveDto, DataLayer.Timesheet>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetSaveDailyDto, TimesheetDaily>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntrySaveDto, TimesheetEntry>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.Timesheet, TimesheetDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryDetailsDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetDaily, TimesheetDaily>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetEntry, TimesheetEntry>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistory>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistoryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistoryCreateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
