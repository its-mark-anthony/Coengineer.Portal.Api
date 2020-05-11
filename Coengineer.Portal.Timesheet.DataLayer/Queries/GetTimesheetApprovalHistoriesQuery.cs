using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetApprovalHistoriesQuery : DbQueryCollectionBase<TimesheetApprovalHistory>
    {
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetApprovalHistoriesQuery(DbRequest request, TimesheetsDbContext context)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<TimesheetApprovalHistory>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimesheetApprovalHistories
                    .AsNoTracking()
                    .ApplyFiltering(_request.FilterQuery)
                    .ApplyPaging(_request.Paging)
            );
        }
    }
}
