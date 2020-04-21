using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetEntriesQuery : DbQueryCollectionBase<TimesheetEntry>
    {
        private readonly TimesheetsDbContext _context;

        public GetTimesheetEntriesQuery(TimesheetsDbContext context)
        {
            _context = context;
        }

        protected override async Task<IQueryable<TimesheetEntry>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetEntries
                    .Where(timesheetEntry => !timesheetEntry.IsDeleted)
                    .AsNoTracking()
            );
        }
    }
}
