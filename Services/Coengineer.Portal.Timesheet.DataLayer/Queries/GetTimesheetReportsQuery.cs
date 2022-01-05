using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetReportsQuery : DbQueryBase<Timesheet, TimesheetsCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetTimesheetReportsQuery(
            TimesheetDbContext context,
            Request<TimesheetsCriteria> request)
            : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var dbRequest = new Request<TimesheetsCriteria>(Criteria);
            var mainQuery = new GetTimesheetsQuery(_context, dbRequest);
            var timesheetResponse = await mainQuery.ExecuteQueryAsync();
            if (timesheetResponse.Failed)
            {
                throw new Exception(timesheetResponse.ErrorMessage);
            }

            var timesheets = timesheetResponse.Data;
            //if (Criteria.IncludeDaily)
            //{
            //    timesheets = timesheets
            //        .Select(timesheet =>
            //        {
            //            timesheet.TimesheetDailies = timesheet.TimesheetDailies
            //                .AsQueryable()
            //                .ConditionalWhere(() => Criteria.DateEntry.HasValue,
            //                    daily => daily.DateEntry == Criteria.DateEntry.Value)
            //                .ConditionalWhere(() => Criteria.DateFrom.HasValue,
            //                    daily => daily.DateEntry >= Criteria.DateFrom)
            //                .ConditionalWhere(() => Criteria.DateTo.HasValue,
            //                    daily => daily.DateEntry <= Criteria.DateTo)
            //                .ToHashSet();
            //            if (Criteria.IncludeEntry)
            //            {
            //                timesheet.TimesheetDailies = timesheet.TimesheetDailies
            //                    .Select(daily =>
            //                    {
            //                        daily.TimesheetEntries = daily.TimesheetEntries
            //                            .AsQueryable()
            //                            .ConditionalWhere(() => !Criteria.TaskIds.IsNullOrEmpty(),
            //                                entry => Criteria.TaskIds.Contains(entry.TaskId))
            //                            .ToHashSet();

            //                        return daily;
            //                    })
            //                    .ToHashSet();
            //            }

            //            return timesheet;
            //        });
            //}

            return await Task.Run(() => timesheets.AsQueryable());
        }
    }
}
