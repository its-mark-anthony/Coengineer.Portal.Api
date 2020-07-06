using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetByReferenceId : DbQueryBase<Timesheet>
    {
        private readonly Guid _referenceId;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetByReferenceId(Guid referenceId, TimesheetsDbContext context)
        {
            _referenceId = referenceId;
            _context = context;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            var timesheet = await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => timesheet.ReferenceId.Equals(_referenceId));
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
