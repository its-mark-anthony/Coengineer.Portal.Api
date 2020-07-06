using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    [BypassSecurityChain]
    public class GetTimesheetForApprovalQuery : DbQueryBase<Timesheet>
    {
        private readonly Guid _id;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetForApprovalQuery(
            TimesheetsDbContext context,
            Guid id)
        {
            _id = id;
            _context = context;
        }

        protected async override Task<Timesheet> PerformQueryAsync()
        {
            return await _context.Timesheets
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => timesheet.Id == _id
                    && timesheet.Status == ApprovalStatus.WaitingForApproval);
        }
    }
}
