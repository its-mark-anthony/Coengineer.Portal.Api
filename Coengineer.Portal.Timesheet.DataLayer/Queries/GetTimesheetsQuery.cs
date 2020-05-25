using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetsQuery(DbRequest request, TimesheetsDbContext context)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var query = _context.Timesheets
                    .AsNoTracking()
                    .ApplyFiltering(_request.FilterQuery);
                TotalCount = query.Count();

                return query
                    .ApplyPaging(_request.Paging)
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries)
                    .Include(timesheet => timesheet.TimesheetApprovalHistories);
            });
        }
    }
}
