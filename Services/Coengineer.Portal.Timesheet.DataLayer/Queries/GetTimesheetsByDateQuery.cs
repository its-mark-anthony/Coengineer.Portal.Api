using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsByDateQuery : DbQueryBase<Timesheet>
    {
        private readonly LocalDateTime _date;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetsByDateQuery(LocalDateTime date, TimesheetsDbContext context)
        {
            _date = date;
            _context = context;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            return await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .AsNoTracking()
                .FirstOrDefaultAsync(entity => _date >= entity.DateFrom && _date <= entity.DateTo);
        }
    }
}
