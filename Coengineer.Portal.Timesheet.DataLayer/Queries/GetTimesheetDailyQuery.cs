using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetDailyQuery : DbQueryBase<TimesheetDaily>
    {
        private readonly TimesheetsDbContext _context;
        private readonly Guid _id;

        public GetTimesheetDailyQuery(TimesheetsDbContext context, Guid id)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<TimesheetDaily> PerformQueryAsync()
        {
            return await _context.TimesheetDailies
                .Include(dailies => dailies.TimesheetEntries)
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheetDaily => timesheetDaily.Id.Equals(_id));
        }
    }
}
