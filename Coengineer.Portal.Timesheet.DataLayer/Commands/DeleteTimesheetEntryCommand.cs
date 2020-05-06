using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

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
            var deletedEntity = _context.TimesheetEntries.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetEntry>.Error(Resource.GetString(TimesheetResource.TimesheetEntryDeletionError));

            return DbResult<TimesheetEntry>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
