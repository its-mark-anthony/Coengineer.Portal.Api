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
                        "Date Entry", 
                        DataType.DateRange),
                    new ReportTemplateFilterDto(
                        nameof(timesheetFilter.UserIds),
                        "User",
                        DataType.Option),
                    new ReportTemplateFilterDto(
                        nameof(timesheetFilter.ProjectIds),
                        "Project",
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
                        "Date Entry",
                        DataType.Date),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTimeIn), 
                        "Time In",
                        DataType.Time),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTimeOut),
                        "Time Out",
                        DataType.Time),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTaskName),
                        "Task",
                        DataType.String),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetComment),
                        "Comment",
                        DataType.String),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetBillableHours),
                        "Billable Hours",
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetNonBillableHours),
                        "Non-Billable Hours",
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetWorkHours),
                        "Work Hours",
                        DataType.Numeric, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetLeaveHours),
                        "Leave Hours",
                        DataType.String, GetNumericSummaryOption()),
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.TimesheetTotalHours),
                        "Total Hours",
                        DataType.Numeric, GetNumericSummaryOption())
                });
            _reportTemplateModel.AddColumnGroup(timesheetColumnGroup);

            // Build Others Columns
            var otherColumnGroup = new ReportTemplateColumnGroupDto("Others",
                new List<ReportTemplateColumnDto>()
                {
                    new ReportTemplateColumnDto(
                        nameof(timesheetColumn.ProjectName),
                        "Project",
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserEmail),
                        "User Email",
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserFullName),
                        "User Full Name",
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserMobilePhone),
                        "User Mobile",
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timesheetColumn.UserEmployeeId),
                        "User Employee Id",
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
