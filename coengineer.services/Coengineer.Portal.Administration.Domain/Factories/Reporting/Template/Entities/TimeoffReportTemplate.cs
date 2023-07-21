using System.Collections.Generic;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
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
                        GetDisplayName<ReportTimeoffRequestDto>(entity => entity.DateRange),
                        DataType.DateRange),
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.UserIds),
                        GetDisplayName<ReportTimeoffRequestDto>(entity => entity.UserIds),
                        DataType.Option),
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.Types),
                        GetDisplayName<ReportTimeoffRequestDto>(entity => entity.Types),
                        DataType.Option),
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.DayTypes),
                        GetDisplayName<ReportTimeoffRequestDto>(entity => entity.DayTypes),
                        DataType.Option),
                    new ReportTemplateFilterDto(
                        nameof(timeoffFilter.Statuses),
                        GetDisplayName<ReportTimeoffRequestDto>(entity => entity.Statuses),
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
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.TimeoffDateEntry),
                        DataType.Date),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffDayRange),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.TimeoffDayRange),
                        DataType.Enum),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffType),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.TimeoffType),
                        DataType.Enum),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffComment),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.TimeoffComment),
                        DataType.String),
                    new ReportTemplateColumnDto(
                        nameof(timeoffColumn.TimeoffDuration),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.TimeoffDuration),
                        DataType.Numeric)
                });
            _reportTemplateModel.AddColumnGroup(timeoffColumnGroup);

            // Build Others Columns
            var otherColumnGroup = new ReportTemplateColumnGroupDto("Others",
                new List<ReportTemplateColumnDto>()
                {
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserEmail),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.UserEmail),
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserFullName),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.UserFullName),
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserMobilePhone),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.UserMobilePhone),
                        DataType.String),
                  new ReportTemplateColumnDto(
                        nameof(timeoffColumn.UserEmployeeId),
                        GetDisplayName<ReportTimeoffResponseDto>(entity => entity.UserEmployeeId),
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
