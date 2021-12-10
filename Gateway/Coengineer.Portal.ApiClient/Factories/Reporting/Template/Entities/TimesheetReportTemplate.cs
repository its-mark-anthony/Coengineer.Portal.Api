using System.Collections.Generic;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class TimesheetReportTemplate : ReportTemplateBase, IReportTemplate<ReportTemplateModel>
    {
        private readonly ReportTemplateModel _reportTemplateModel;

        public TimesheetReportTemplate()
        {
            _reportTemplateModel = new ReportTemplateModel(EntityType.Timesheet, "Timesheet Report");
        }

        public void BuildFilterGroups()
        {
            // Build Timesheet Filters
            var timesheetFilter = new ReportTimesheetRequestDto();
            var timesheetFilterGroup = new ReportTemplateFilterGroupDto("Timesheet Filters",
                new List<ReportTemplateFilterDto>()
                {
                    new ReportTemplateFilterDto(
                        nameof(timesheetFilter.DateRange),
                        GetDisplayName<ReportTimesheetRequestDto>(entity => entity.DateRange),
                        DataType.DateRange),
                    new ReportTemplateFilterDto(
                        nameof(timesheetFilter.UserIds),
                        GetDisplayName<ReportTimesheetRequestDto>(entity => entity.UserIds),
                        DataType.Option),
                    new ReportTemplateFilterDto(
                        nameof(timesheetFilter.ProjectIds),
                        GetDisplayName<ReportTimesheetRequestDto>(entity => entity.ProjectIds),
                        DataType.Option)
                });
            _reportTemplateModel.AddFilterGroup(timesheetFilterGroup);
        }

        public void BuildColumnGroups()
        {
            // Build Timesheet Columns
            var timesheetColumn = new ReportTimesheetResponseDto();
            var timesheetColumnGroup = new ReportTemplateColumnGroupDto("Timesheet",
                new List<ReportTemplateColumnDto>()
                {
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetDateEntry),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetDateEntry),
                        DataType.Date),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTimeIn),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetTimeIn),
                        DataType.Time),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTimeOut),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetTimeOut),
                        DataType.Time),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTaskName),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetTaskName),
                        DataType.String),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetComment),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetComment),
                        DataType.String),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetBillableHours),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetBillableHours),
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetNonBillableHours),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetNonBillableHours),
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetWorkHours),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetWorkHours),
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetLeaveHours),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetLeaveHours),
                        DataType.String, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTotalHours),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetTotalHours),
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetStandardWorkHours),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetStandardWorkHours),
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetUtilisation),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.TimesheetUtilisation),
                        DataType.Numeric, GetNumericSummaryOption())
                });
            _reportTemplateModel.AddColumnGroup(timesheetColumnGroup);

            // Build Others Columns
            var otherColumnGroup = new ReportTemplateColumnGroupDto("Others",
                new List<ReportTemplateColumnDto>()
                {
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.ProjectName),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.ProjectName),
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserEmail),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.UserEmail),
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserFullName),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.UserFullName),
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserMobilePhone),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.UserMobilePhone),
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserEmployeeId),
                        GetDisplayName<ReportTimesheetResponseDto>(entity => entity.UserEmployeeId),
                        DataType.String)
                });
            _reportTemplateModel.AddColumnGroup(otherColumnGroup);
        }

        public void BuildRowGroups()
        {
            // TODO(apascual): Do we need this? I think we don't lol.
        }

        public ReportTemplateModel GetTemplate()
        {
            return _reportTemplateModel;
        }
    }
}
