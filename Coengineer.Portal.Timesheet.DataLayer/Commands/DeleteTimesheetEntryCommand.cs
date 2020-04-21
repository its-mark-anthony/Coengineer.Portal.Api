using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetEntryCommand : DbCommandBase<TimesheetEntry>
    {
        private readonly TimesheetEntry _payload;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetEntryCommand(TimesheetEntry payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetEntry>> PerformCommandAsync()
        {
            _context.Entry(_payload).Property(property => property.IsDeleted).IsModified = true;
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetEntry>.Error(Resources.TimesheetEntryDeletionError);

            return DbResult<TimesheetEntry>.Success(_payload, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
