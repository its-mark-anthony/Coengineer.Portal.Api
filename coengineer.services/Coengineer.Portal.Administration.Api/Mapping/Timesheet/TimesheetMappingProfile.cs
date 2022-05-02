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
            CreateMap<Timesheet, TimesheetDto>(MemberList.Destination)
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

            // Command Model and Queries Mappings
            CreateMap<TimesheetSaveDto, TimesheetSaveCommandModel>(MemberList.Destination);
            CreateMap<TimesheetSaveDailyDto, TimesheetSaveDailyModel>(MemberList.Destination);
            CreateMap<TimesheetSaveEntryDto, TimesheetSaveEntryModel>(MemberList.Destination);
            CreateMap<TimesheetsCriteria, TimesheetListCriteria>(MemberList.Destination);

            // TODO(apascual): Check all of these mapping for report generate. Do we need all of these? optimize if possible
            CreateMap<Timesheet, TimesheetSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timesheet, TimesheetReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timesheet, TimesheetReportResponseDto>(MemberList.Destination)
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

            CreateMap<TaskActualHours, TaskActualHoursDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetDto, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetEntryDto, TimesheetReportResponseDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetStatusCriteriaDto, TimesheetStatusMonthCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.Date,
                    opt => opt.MapFrom(source => source.Date ?? Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)));
        }
    }
}
