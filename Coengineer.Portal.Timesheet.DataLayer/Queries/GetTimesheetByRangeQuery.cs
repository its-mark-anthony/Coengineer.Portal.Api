using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetByRangeQuery : DbQueryBase<Timesheet>
    {
        private readonly TimesheetsDbContext _context;
        private readonly LocalDateTime _dateFrom;
        private readonly LocalDateTime _dateTo;

        public GetTimesheetByRangeQuery(LocalDateTime dateFrom, LocalDateTime dateTo, TimesheetsDbContext context)
        {
            _context = context;
            _dateFrom = dateFrom;
            _dateTo = dateTo;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            return await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => timesheet.DateFrom.Equals(_dateFrom) && timesheet.DateTo.Equals(_dateTo));
        }
    }
}
