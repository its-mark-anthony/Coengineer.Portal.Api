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
            CreateMap<DataLayer.Timesheet, TimesheetDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetProcessEntryDto, DataLayer.Timesheet>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetProcessEntryDto, TimesheetCreateDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetDaily, TimesheetDaily>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetDailyUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetEntry, TimesheetEntry>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetEntryUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistory>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistoryDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistoryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistoryCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetApprovalHistory, TimesheetApprovalHistoryUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
