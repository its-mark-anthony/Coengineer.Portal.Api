using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetEntriesCommand : DbCommandBase<TimesheetEntry>
    {
        private readonly TimesheetsDbContext _context;
        private readonly IEnumerable<TimesheetEntry> _payloads;

        public DeleteTimesheetEntriesCommand(
            IEnumerable<TimesheetEntry> payloads,
            TimesheetsDbContext context)
        {
            _context = context;
            _payloads = payloads;
        }

        protected override async Task<DbResult<TimesheetEntry>> PerformCommandAsync()
        {
            _context.RemoveRange(_payloads);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<TimesheetEntry>.Error(Resource.GetString(TimesheetResource.TimesheetEntryDeletionError));
            return DbResult<TimesheetEntry>.Success(null, 0);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
