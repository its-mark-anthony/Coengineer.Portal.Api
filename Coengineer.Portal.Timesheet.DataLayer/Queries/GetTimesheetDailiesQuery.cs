using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetDailiesQuery : DbQueryCollectionBase<TimesheetDaily>
    {
        private readonly TimesheetsDbContext _context;
        private readonly DbRequest _request;

        public GetTimesheetDailiesQuery(TimesheetsDbContext context, DbRequest request)
        {
            _context = context;
            _request = request;
        }

        protected override async Task<IQueryable<TimesheetDaily>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetDailies.AsQueryable()
                    .SelectPage(_request.Paging)
                    .AsNoTracking()
            );
        }
    }
}
