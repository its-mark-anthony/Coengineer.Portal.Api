using System.Linq;
using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Timesheet, TimesheetDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.BillableHours,
                    opt => opt.MapFrom(source => 
                        source.TimesheetDailies.Sum(daily => 
                            daily.TimesheetEntries.Where(entry => 
                                entry.BillingType == BillingType.Billable).Sum(entry => entry.Hours))))
                .ForMember(
                    destination => destination.NonBillableHours,
                    opt => opt.MapFrom(source =>
                        source.TimesheetDailies.Sum(daily =>
                            daily.TimesheetEntries.Where(entry =>
                                entry.BillingType == BillingType.NonBillable).Sum(entry => entry.Hours))))
                .ReverseMap();

            CreateMap<DataLayer.Timesheet, TimesheetDetailsDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.BillableHours,
                    opt => opt.MapFrom(source =>
                        source.TimesheetDailies.Sum(daily =>
                            daily.TimesheetEntries.Where(entry =>
                                entry.BillingType == BillingType.Billable).Sum(entry => entry.Hours))))
                .ForMember(
                    destination => destination.NonBillableHours,
                    opt => opt.MapFrom(source =>
                        source.TimesheetDailies.Sum(daily =>
                            daily.TimesheetEntries.Where(entry =>
                                entry.BillingType == BillingType.NonBillable).Sum(entry => entry.Hours))))
                .ReverseMap();

            // TODO(apascual): Check all of these mapping for report generate. Do we need all of these? optimize if possible
            CreateMap<DataLayer.Timesheet, TimesheetSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timesheet, TimesheetReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.BillableHours,
                    opt => opt.MapFrom(source =>
                        source.TimesheetDailies.Sum(daily =>
                            daily.TimesheetEntries.Where(entry =>
                                entry.BillingType == BillingType.Billable).Sum(entry => entry.Hours))))
                .ForMember(
                    destination => destination.NonBillableHours,
                    opt => opt.MapFrom(source =>
                        source.TimesheetDailies.Sum(daily =>
                            daily.TimesheetEntries.Where(entry =>
                                entry.BillingType == BillingType.NonBillable).Sum(entry => entry.Hours))))
                .ReverseMap();

            CreateMap<TimesheetDaily, TimesheetDailyDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetSaveDailyDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetDaily, TimesheetReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.BillableHours,
                    opt => opt.MapFrom(source =>
                            source.TimesheetEntries.Where(entry =>
                                entry.BillingType == BillingType.Billable).Sum(entry => entry.Hours)))
                .ForMember(
                    destination => destination.NonBillableHours,
                    opt => opt.MapFrom(source =>
                            source.TimesheetEntries.Where(entry =>
                                entry.BillingType == BillingType.NonBillable).Sum(entry => entry.Hours)))
                .ReverseMap();

            CreateMap<TimesheetEntry, TimesheetEntryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetSaveEntryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntry, TimesheetReportResponseDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.BillableHours,
                    opt => opt.MapFrom(source => source.BillingType == BillingType.Billable ? source.Hours : 0))
                .ForMember(
                    destination => destination.NonBillableHours,
                    opt => opt.MapFrom(source => source.BillingType == BillingType.NonBillable ? source.Hours : 0))
                .ReverseMap();

            CreateMap<Timeoff, TimeoffDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffRangeUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffReportResponseDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffRange, TimeoffRangeDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffRange, TimeoffRangeCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffRangeCreateDto>(MemberList.Destination).ReverseMap();

            CreateMap<TaskActualHours, TaskActualHoursDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetDetailsDto, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntryDto, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();
        }
    }
}
