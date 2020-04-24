using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetApprovalHistoryQuery : DbQueryBase<TimesheetApprovalHistory>
    {
        private readonly Guid _payloadId;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetApprovalHistoryQuery(Guid payloadId, TimesheetsDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<TimesheetApprovalHistory> PerformQueryAsync()
        {
            return await _context.TimesheetApprovalHistories
                    .AsNoTracking()
                    .FirstOrDefaultAsync(history => history.Id == _payloadId);
        }
    }
}
