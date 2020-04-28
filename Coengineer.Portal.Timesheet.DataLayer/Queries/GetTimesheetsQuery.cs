using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly TimesheetsDbContext _context;

        public GetTimesheetsQuery(TimesheetsDbContext context)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Timesheets
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries)
                    .Include(timesheet => timesheet.TimesheetApprovalHistories)
                    .AsNoTracking()
            );
        }
    }
}
