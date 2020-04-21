using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetDailiesQuery : DbQueryCollectionBase<TimesheetDaily>
    {
        private readonly TimesheetsDbContext _context;

        public GetTimesheetDailiesQuery(TimesheetsDbContext context)
        {
            _context = context;
        }

        protected override async Task<IQueryable<TimesheetDaily>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetDailies
                    .Where(timesheetDaily => !timesheetDaily.IsDeleted)
                    .AsNoTracking()
            );
        }
    }
}
