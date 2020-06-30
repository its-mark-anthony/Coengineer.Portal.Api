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

            timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                .OrderBy(history => history.ApprovedOn)
                .ToHashSet();
            timesheet.TimesheetDailies = timesheet.TimesheetDailies
                .Select(daily => {
                    daily.TimesheetEntries = daily.TimesheetEntries
                        .OrderBy(entry => entry.TimeIn)
                        .ToHashSet();
                    return daily;
                })
                .OrderBy(daily => daily.DateEntry)
                .ToHashSet();

            return timesheet;
        }
    }
}
