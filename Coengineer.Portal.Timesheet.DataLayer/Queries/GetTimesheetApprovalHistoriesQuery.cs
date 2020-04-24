using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetApprovalHistoriesQuery : DbQueryCollectionBase<TimesheetApprovalHistory>
    {
        private readonly TimesheetsDbContext _context;

        public GetTimesheetApprovalHistoriesQuery(TimesheetsDbContext context)
        {
            _context = context;
        }

        protected async override Task<IQueryable<TimesheetApprovalHistory>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetApprovalHistories
                    .AsNoTracking()
            );
        }
    }
}
