using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetForApprovalQuery : DbQueryBase<Timesheet>
    {
        private readonly int _approvalOrderNumber;
        private readonly Guid _id;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetForApprovalQuery(
            TimesheetsDbContext context,
            int approvalOrderNumber,
            Guid id)
        {
            _approvalOrderNumber = approvalOrderNumber;
            _id = id;
            _context = context;
        }

        protected async override Task<Timesheet> PerformQueryAsync()
        {
            return await _context.Timesheets
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => timesheet.Id == _id
                    && timesheet.ApprovalSequenceNumber == _approvalOrderNumber
                    && timesheet.Status == (int)ApprovalStatus.WaitingForApproval);
        }
    }
}
