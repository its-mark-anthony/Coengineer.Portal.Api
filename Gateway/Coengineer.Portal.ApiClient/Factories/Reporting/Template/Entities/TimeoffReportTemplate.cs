using System.Collections.Generic;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class TimeoffReportTemplate : ReportTemplateBase, IReportTemplate<ReportTemplateModel>
    {
        private readonly ReportTemplateModel _reportTemplateModel;

        public TimeoffReportTemplate()
        {
            _reportTemplateModel = new ReportTemplateModel(EntityType.Timeoff, "Timeoff Report");
        }

        public void BuildFilterGroups()
        {
            // Build Timesheet Filters
            var timeoffFilter = new ReportTimeoffRequestDto();
            var timeoffFilterGroup = new ReportTemplateFilterGroupDto("Timeoff Filters",
                new List<ReportTemplateFilterDto>()
                {
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.DateRange),
                        "Date Entry",
                        DataType.DateRange),
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.UserIds),
                        "User",
                        DataType.Option),
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.Types),
                        "Type",
                        DataType.Option),
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.DayTypes),
                        "Range",
                        DataType.Option)
                });
            _reportTemplateModel.AddFilterGroup(timeoffFilterGroup);
        }

        public void BuildColumnGroups()
        {
            // Build Timesheet Columns
            var timeoffColumn = new ReportTimeoffResponseDto();
            var timeoffColumnGroup = new ReportTemplateColumnGroupDto("Timeoff",
                new List<ReportTemplateColumnDto>()
                {
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffDateEntry),
                        "Date Entry",
                        DataType.Date),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffDayRange),
                        "Range",
                        DataType.Enum),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffType),
                        "Type",
                        DataType.Enum),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffComment),
                        "Comment",
                        DataType.String),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffDuration),
                        "Duration",
                        DataType.Numeric)
                });
            _reportTemplateModel.AddColumnGroup(timeoffColumnGroup);

            // Build Others Columns
            var otherColumnGroup = new ReportTemplateColumnGroupDto("Others",
                new List<ReportTemplateColumnDto>()
                {
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserEmail),
                        "User Email",
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserFullName),
                        "User Full Name",
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserMobilePhone),
                        "User Mobile",
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserEmployeeId),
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
