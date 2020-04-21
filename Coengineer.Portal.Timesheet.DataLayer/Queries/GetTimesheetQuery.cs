using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetQuery : DbQueryBase<Timesheet>
    {
        private readonly TimesheetsDbContext _context;
        private readonly Guid _id;

        public GetTimesheetQuery(TimesheetsDbContext context, Guid id)
        {
            _context = context;
            _id = id;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            return await _context.Timesheets
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => !timesheet.IsDeleted && timesheet.Id.Equals(_id));
        }
    }
}
