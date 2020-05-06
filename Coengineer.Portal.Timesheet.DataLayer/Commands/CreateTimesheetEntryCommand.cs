using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class CreateTimesheetEntryCommand : DbCommandBase<TimesheetEntry>
    {
        private readonly TimesheetEntry _payload;
        private readonly TimesheetsDbContext _context;

        public CreateTimesheetEntryCommand(TimesheetsDbContext context, TimesheetEntry payload)
        {
            _context = context;
            _payload = payload;
        }

        protected override async Task<DbResult<TimesheetEntry>> PerformCommandAsync()
        {
            var addResult = await _context.TimesheetEntries.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetEntry>.Error(Resource.GetString(TimesheetResource.TimesheetEntryCreationError));

            return DbResult<TimesheetEntry>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO(apascual): Do the validation of payload before hand
            return true;
        }
    }
}
