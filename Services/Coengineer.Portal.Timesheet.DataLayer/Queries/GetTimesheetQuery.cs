using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetQuery : DbQueryBase<Timesheet>
    {
        private readonly TimesheetsDbContext _context;
        private readonly Guid _id;

        public GetTimesheetQuery(TimesheetsDbContext context, Guid id)
        {
            _context = context;
            _id = id;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            var timesheet = await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => timesheet.Id.Equals(_id));
            if (timesheet == null) return timesheet;

            timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                .AsQueryable()
                .ToOrderedHashset(history => history.ApprovedOn);
            timesheet.TimesheetDailies = timesheet.TimesheetDailies
                .Select(daily =>
                {
                    daily.TimesheetEntries = daily.TimesheetEntries
                        .AsQueryable()
                        .ToOrderedHashset(entry => entry.TimeIn);
                    return daily;
                })
                .AsQueryable()
                .ToOrderedHashset(daily => daily.DateEntry);

            return timesheet;
        }
    }
}
