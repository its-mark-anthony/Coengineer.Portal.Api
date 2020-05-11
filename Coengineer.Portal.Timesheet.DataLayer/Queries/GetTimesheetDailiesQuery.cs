using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetDailiesQuery : DbQueryCollectionBase<TimesheetDaily>
    {
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetDailiesQuery(DbRequest request, TimesheetsDbContext context)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<TimesheetDaily>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetDailies
                    .ApplyFiltering(_request.FilterQuery)
                    .ApplyPaging(_request.Paging)
                    .AsNoTracking()
                    .Include(dailies => dailies.TimesheetEntries)
            );
        }
    }
}
