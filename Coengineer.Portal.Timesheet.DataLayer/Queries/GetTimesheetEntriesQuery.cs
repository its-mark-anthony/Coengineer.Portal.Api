using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetEntriesQuery : DbQueryCollectionBase<TimesheetEntry>
    {
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetEntriesQuery(DbRequest request, TimesheetsDbContext context)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<TimesheetEntry>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetEntries
                    .AsNoTracking()
                    .ApplyFiltering(_request.FilterQuery)
                    .ApplyPaging(_request.Paging)
            );
        }
    }
}
