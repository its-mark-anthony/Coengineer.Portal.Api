using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetCommand : DbCommandBase<Timesheet>
    {
        private readonly Timesheet _payload;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetCommand(Timesheet payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Timesheet>> PerformCommandAsync()
        {
            _context.Entry(_payload).Property(timesheet => timesheet.IsDeleted).IsModified = true;
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Timesheet>.Error(Resources.TimesheetDeletionError);

            return DbResult<Timesheet>.Success(_payload, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
