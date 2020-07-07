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
            var loggedUserId = UserContext.GetInstance().UserId;
            var timesheet = await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .AsNoTracking()
                .FirstOrDefaultAsync(entity => entity.UserId == loggedUserId
                    && _date >= entity.DateFrom && _date <= entity.DateTo);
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
