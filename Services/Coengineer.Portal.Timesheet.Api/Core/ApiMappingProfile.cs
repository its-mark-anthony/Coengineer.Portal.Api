using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Timesheet, TimesheetDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetApprovalQueueDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetOverdueDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetDaily, TimesheetDailyDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetSaveDailyDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetEntry, TimesheetEntryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetSaveEntryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();

            CreateMap<Timeoff, TimeoffDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffCreateDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffApprovalQueueDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffReportResponseDto>(MemberList.Destination).ReverseMap();

            CreateMap<TaskActualHours, TaskActualHoursDto>(MemberList.Destination).ReverseMap();
        }
    }
}
