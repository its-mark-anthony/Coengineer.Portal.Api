using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetByReferenceId : DbQueryBase<Timesheet>
    {
        private readonly Guid _referenceId;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetByReferenceId(Guid referenceId, TimesheetsDbContext context)
        {
            _referenceId = referenceId;
            _context = context;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            return await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => timesheet.ReferenceId.Equals(_referenceId));
        }
    }
}
