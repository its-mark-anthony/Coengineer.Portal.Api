using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetEntryQuery : DbQueryBase<TimesheetEntry>
    {
        private readonly TimesheetsDbContext _context;
        private readonly Guid _id;

        public GetTimesheetEntryQuery(TimesheetsDbContext context, Guid id)
        {
            _context = context;
            _id = id;
        }

        protected override async Task<TimesheetEntry> PerformQueryAsync()
        {
            return await _context.TimesheetEntries
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheetEntry => !timesheetEntry.IsDeleted && timesheetEntry.Id.Equals(_id));
        }
    }
}
