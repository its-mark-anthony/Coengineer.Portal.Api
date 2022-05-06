using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimesheetOverdueQuery :
        IDbQuery2<TimesheetDto, TimesheetOverduesCriteria>
    { }

    public class TimesheetOverdueQuery :
        DbQueryBase2<TimesheetDto, TimesheetOverduesCriteria>,
        ITimesheetOverdueQuery
    {
        public TimesheetOverdueQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TimesheetDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var overdueOffset = DateTimeOffset.Now.AddDays(GetOverdueOffset() * -1);
            var dateToday = Instant.FromDateTimeOffset(overdueOffset);
            var query = context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.ApprovalHistories)
                .AsNoTracking()
                .Where(timesheet => timesheet.DateTo < dateToday ||
                           (timesheet.DateFrom <= dateToday && dateToday <= timesheet.DateTo))
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    timesheet => timesheet.Id == _criteria.Id)
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    timesheet => _criteria.Ids.Contains(timesheet.Id))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == _criteria.UserId)
                .ConditionalWhere(() => _criteria.DateFrom.HasValue,
                    timesheet => timesheet.DateFrom <= _criteria.DateFrom.Value)
                .ConditionalWhere(() => _criteria.DateTo.HasValue,
                    timesheet => timesheet.DateTo >= _criteria.DateTo.Value)
                .AsEnumerable();

            var timeOffRanges = context.TimeoffRanges
                .AsNoTracking()
                .Include(range => range.Timeoffs)
                .Where(range => query.Any(timesheet => timesheet.UserId == range.UserId))
                .ToList();

            var timesheets = query
                .Select(timesheet => new TimesheetDto()
                {
                    Id = timesheet.Id,
                    UserId = timesheet.UserId,
                    DateFrom = timesheet.DateFrom,
                    DateTo = timesheet.DateTo,
                    BillableHours = timesheet.TimesheetDailies?.Sum(daily =>
                                daily.TimesheetEntries.Where(entry =>
                                    entry.BillingType == BillingType.Billable).Sum(entry => entry.Hours)) ?? 0M,
                    NonBillableHours = timesheet.TimesheetDailies?.Sum(daily =>
                                daily.TimesheetEntries.Where(entry =>
                                    entry.BillingType == BillingType.NonBillable).Sum(entry => entry.Hours)) ?? 0M,
                    CreatedOn = timesheet.CreatedOn,
                    CreatorId = timesheet.CreatorId,
                    CreatedBy = timesheet.CreatedBy,
                    TimesheetDailies = timesheet.TimesheetDailies?.Select(daily => new TimesheetDailyDto()
                    {
                        Id = daily.Id,
                        DateEntry = daily.DateEntry,
                        TimesheetEntries = daily.TimesheetEntries?.Select(entry => new TimesheetEntryDto()
                        {
                            Id = entry.Id,
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                            BillingType = entry.BillingType,
                            TaskId = entry.TaskId,
                            Comment = entry.Comment,
                            Hours = entry.Hours,
                        })
                        .OrderBy(entry => entry.TimeIn)
                        .ToArray(),
                    })
                    .OrderByDescending(daily => daily.DateEntry)
                    .ToArray(),
                    ApprovalStatus = timesheet.Status,
                    TimeoffHours = GetTimeoffHours(timeOffRanges, timesheet),
                })
            .ToList();

            // Get Unregistered Timesheet week
            if (!timesheets.IsNullOrEmpty())
            {
                var data = timesheets.OrderBy(range => range.DateFrom).Take(1);
                var date = NodatimeUtility.ConvertDateTimeToInstant(overdueOffset.DateTime);
                var weekRange = NodatimeUtility.GetWeeksByDateRange(data.FirstOrDefault().DateFrom, date);
                var unregisteredWeek = weekRange.Where(range =>
                    !timesheets.Exists(timesheet => timesheet.DateFrom == range.StartDate)
                    );

                timesheets.AddRange(
                    unregisteredWeek.Select(week =>
                    {
                        var timesheet = new Timesheet()
                        {
                            UserId = _criteria.UserId.Value,
                            DateFrom = week.StartDate.Value,
                            DateTo = week.EndDate.Value,
                        };
                        return new TimesheetDto()
                        {
                            UserId = _criteria.UserId.Value,
                            DateFrom = week.StartDate.Value,
                            DateTo = week.EndDate.Value,
                            TimeoffHours = GetTimeoffHours(timeOffRanges, timesheet),
                        };
                    }).ToList()
                );
            }

            return timesheets
                .Where(entity => CommonUtility.GetUnsubmittedStatuses().Contains(entity.ApprovalStatus))
                .Where(entity => entity.TotalHours.Equals(0))
                .AsQueryable();
        }

        private static decimal GetTimeoffHours(List<TimeoffRange> timeOffRanges, Timesheet timesheet)
        {
            var timeOffRange = timeOffRanges
                        .Where(range => range.StartDate >= timesheet.DateFrom &&
                               range.EndDate <= timesheet.DateTo &&
                               range.UserId == timesheet.UserId);
            return timeOffRange?
                .Select(range => new TimeoffRangeDto()
                {
                    Id = range.Id,
                    Timeoffs = range.Timeoffs.Select(timeoff => new TimeoffDto()
                    {
                        Id = timeoff.Id,
                        DurationInHours = timeoff.DurationInHours,
                    }).ToArray()
                })
                .SelectMany(range => range.Timeoffs)
                .Sum(timeoff => timeoff.DurationInHours) ?? 0M;
        }

        private int GetOverdueOffset()
        {
            int overdueOffeset = 0;
            var context = (DbContext as AdministrationDbContext);
            var coreSettingsCategories = context.CoreSettingCategories
                .Include(categories => categories.CoreSettings)
                .Where(categories => categories.EntityType == EntityType.Company)
                .AsEnumerable();
            if (coreSettingsCategories.IsNullOrEmpty()) { return overdueOffeset; }

            CoreSetting coreSetting = null;
            foreach (var category in coreSettingsCategories)
            {
                coreSetting = category.CoreSettings.SingleOrDefault(coreSetting =>
                    coreSetting.Code.Equals(SettingConstants.CompanyTimesheetOverdueDuration));
                if (coreSetting != null)
                    break;
            }
            if (coreSetting == null) { return overdueOffeset; }

            string overdueValue = context.UserSettings
                    .SingleOrDefault(settings => settings.UserId == UserContext.UserId &&
                        settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            if (string.IsNullOrWhiteSpace(overdueValue))
                overdueValue = context.CompanySettings
                        .SingleOrDefault(settings => settings.CompanyId == UserContext.CompanyId &&
                            settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            int.TryParse(overdueValue, out overdueOffeset);
            return overdueOffeset;
        }
    }

    public class TimesheetOverduesCriteria : BaseFilterCriteria
    {
        public Guid? UserId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? WeekStartEntry { get; set; }
    }
}
