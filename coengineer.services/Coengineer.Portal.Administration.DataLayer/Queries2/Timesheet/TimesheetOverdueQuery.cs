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
    public interface ITimesheetOverdueQuery :
        IDbQuery2<TimesheetOverdueSummaryDto, TimesheetOverdueCriteria>
    { }

    public class TimesheetOverdueQuery :
        DbQueryBase2<TimesheetOverdueSummaryDto, TimesheetOverdueCriteria>,
        ITimesheetOverdueQuery
    {
        public TimesheetOverdueQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TimesheetOverdueSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Timesheets.AsNoTracking()
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)
                .AsSplitQuery()
                // Filter by Tenant and Company
                .Where(timesheet => timesheet.TenantId == UserContext.TenantId &&
                    timesheet.CompanyId == UserContext.CompanyId)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    timesheet => timesheet.Id == _criteria.Id)
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    timesheet => _criteria.Ids.Contains(timesheet.Id))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == _criteria.UserId)
                .ConditionalWhere(() => _criteria.WeekStartEntry.HasValue,
                    timesheet => _criteria.WeekStartEntry.Value >= timesheet.DateFrom
                        && _criteria.WeekStartEntry.Value <= timesheet.DateTo)
                .ConditionalWhere(() => _criteria.DateFrom.HasValue && _criteria.DateTo.HasValue,
                    timesheet => timesheet.TimesheetDailies
                        .Any(daily => daily.DateEntry >= _criteria.DateFrom.Value
                            && daily.DateEntry <= _criteria.DateTo.Value));

            if (!query.Any())
            {
                return new List<TimesheetOverdueSummaryDto>().AsQueryable();
            }

            var unsubmittedStatuses = CommonUtility.GetUnsubmittedStatuses();
            var overdues = new List<TimesheetOverdueSummaryDto>
            {
                new TimesheetOverdueSummaryDto
                {
                    UserId = query.FirstOrDefault().UserId,
                    TimesheetsDateFrom = query.OrderByDescending(entity => entity.DateTo)
                        .Select(timesheet => timesheet.DateFrom).ToList(),
                    UnsubmittedTimesheets = query
                    .Where(timesheet => timesheet.ApprovalHistories
                        .Where(history =>
                            history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => unsubmittedStatuses.Contains(history.EntityStatus)))
                    .Select(timesheet => new TimesheetOverdueDto
                    {
                        Id = timesheet.Id,
                        DateFrom = timesheet.DateFrom,
                        DateTo = timesheet.DateTo,
                        TimesheetDailies = timesheet.TimesheetDailies
                            .OrderByDescending(daily => daily.DateEntry).Select(daily => new TimesheetDailyDto()
                        {
                            Id = daily.Id,
                            DateEntry = daily.DateEntry,
                            TimesheetEntries = daily.TimesheetEntries
                            .OrderBy(entry => entry.TimeIn).Select(entry => new TimesheetEntryDto()
                            {
                                Id = entry.Id,
                                TimeIn = entry.TimeIn,
                                TimeOut = entry.TimeOut,
                                BillingType = entry.BillingType,
                                TaskId = entry.TaskId,
                                Comment = entry.Comment,
                            })
                        }),
                    }).ToList(),
                }
            };

            return overdues.AsQueryable();
        }

    }

    public class TimesheetOverdueCriteria : BaseFilterCriteria
    {
        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Guid? UserId { get; set; }

        public Instant? WeekStartEntry { get; set; }
    }
}
