using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetEntriesQuery : DbQueryCollectionBase<TimesheetEntry>
    {
        private readonly TimesheetsDbContext _context;
        private readonly DbRequest _request;

        public GetTimesheetEntriesQuery(TimesheetsDbContext context, DbRequest request)
        {
            _context = context;
            _request = request;
        }

        protected override async Task<IQueryable<TimesheetEntry>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetEntries.AsQueryable()
                    .SelectPage(_request.Paging)
                    .AsNoTracking()
            );
        }
    }
}
