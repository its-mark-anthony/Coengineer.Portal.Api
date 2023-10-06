using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportGenerateTimesheetQuery :
        IDbQuery2<TimesheetDto, ReportGenerateTimesheetQueryFilter>
    { }

    public class ReportGenerateTimesheetQuery :
        DbQueryBase2<TimesheetDto, ReportGenerateTimesheetQueryFilter>,
        IReportGenerateTimesheetQuery
    {

        public ReportGenerateTimesheetQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<TimesheetDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Timesheets.AsNoTracking()
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.TimeoffRanges)
                    .ThenInclude(range => range.Timeoffs
                        .Where(timeoff => timeoff.Type != TimeoffType.TimeOffInLieu))

                // Filter by Tenant and Company
                .Where(timesheet => timesheet.TenantId == UserContext.TenantId &&
                    timesheet.CompanyId == UserContext.CompanyId)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    timesheet => timesheet.Id == _criteria.Id)
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    timesheet => _criteria.Ids.Contains(timesheet.Id))
                .ConditionalWhere(() => !_criteria.UserIds.IsNullOrEmpty(),
                    timesheet => _criteria.UserIds.Contains(timesheet.UserId))
                .ConditionalWhere(() => _criteria.DateFrom.HasValue && _criteria.DateTo.HasValue,
                    timesheet => timesheet.TimesheetDailies
                        .Any(daily => daily.DateEntry >= _criteria.DateFrom.Value
                            && daily.DateEntry <= _criteria.DateTo.Value))
                .ConditionalWhere(() => !_criteria.ProjectIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry => timesheetEntry.TaskId.HasValue && context.ProjectTasks.AsNoTracking()
                            .Where(pt => _criteria.ProjectIds.Any(projectId => projectId == pt.ProjectId))
                            .Select(entity => entity.Id)
                            .Any(taskId => taskId == timesheetEntry.TaskId.Value))
                    ))
                .ConditionalWhere(() =>
                    !_criteria.Statuses.IsNullOrEmpty(),
                    timesheet => timesheet.ApprovalHistories
                        .Where(history =>
                            history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => _criteria.Statuses.Contains(history.EntityStatus)))
                .ConditionalWhere(() => !_criteria.TaskIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry => timesheetEntry.TaskId.HasValue && context.ProjectTasks.AsNoTracking()
                            .Where(pb => _criteria.TaskIds.Any(taskId => taskId == pb.Id))
                            .Select(entity => entity.Id)
                            .Any(taskId => taskId == timesheetEntry.TaskId.Value))
                    ));

            return query
                .OrderByDescending(entity => entity.DateTo)
                .Select(timesheet => new TimesheetDto
                {
                    Id = timesheet.Id,
                    UserId = timesheet.UserId,
                    DateFrom = timesheet.DateFrom,
                    DateTo = timesheet.DateTo,
                    TimesheetDailies = timesheet.TimesheetDailies.OrderByDescending(daily => daily.DateEntry).Select(daily => new TimesheetDailyDto()
                    {
                        Id = daily.Id,
                        DateEntry = daily.DateEntry,
                        TimesheetEntries = daily.TimesheetEntries.OrderBy(entry => entry.TimeIn).Select(entry => new TimesheetEntryDto()
                        {
                            Id = entry.Id,
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                            BillingType = entry.BillingType,
                            TaskId = entry.TaskId,
                            Comment = entry.Comment,
                        })
                    }),
                });
        }
    }

    public class ReportGenerateTimesheetQueryFilter : BaseFilterCriteria
    {
        public IEnumerable<Guid> ProjectIds { get; set; }
        public Instant? DateFrom { get; set; }
        public Instant? DateTo { get; set; }
        public IEnumerable<ApprovalStatus> Statuses { get; set; }
        public IEnumerable<Guid> UserIds { get; set; }
        public IEnumerable<Guid> TaskIds { get; set; }

    }
}
