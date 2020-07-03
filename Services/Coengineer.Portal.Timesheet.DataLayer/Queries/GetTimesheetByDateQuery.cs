using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetByDateQuery : DbQueryBase<Timesheet>
    {
        private readonly Instant _date;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetByDateQuery(Instant date, TimesheetsDbContext context)
        {
            _date = date;
            _context = context;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            var timesheet = await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .AsNoTracking()
                .FirstOrDefaultAsync(entity => _date >= entity.DateFrom && _date <= entity.DateTo);

            if (!Equals(timesheet, null))
            {
                timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                    .OrderBy(history => history.ApprovedOn)
                    .ToHashSet();

                timesheet.TimesheetDailies = timesheet.TimesheetDailies
                    .Select(daily =>
                    {
                        daily.TimesheetEntries = daily.TimesheetEntries
                            .OrderBy(entry => entry.TimeIn)
                            .ToHashSet();
                        return daily;
                    })
                    .OrderBy(daily => daily.DateEntry)
                    .ToHashSet();
            }
            return timesheet;
        }
    }
}
