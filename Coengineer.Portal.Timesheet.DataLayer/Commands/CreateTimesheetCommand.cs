using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class CreateTimesheetCommand : DbCommandBase<Timesheet>
    {
        private readonly Timesheet _payload;
        private readonly TimesheetsDbContext _context;

        public CreateTimesheetCommand(TimesheetsDbContext context, Timesheet payload)
        {
            _context = context;
            _payload = payload;
        }

        protected override async Task<DbResult<Timesheet>> PerformCommandAsync()
        {
            var addResult = await _context.Timesheets.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Timesheet>.Error(Resources.TimesheetCreationError);

            return DbResult<Timesheet>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO(apascual): Do the validation of payload before hand
            throw new NotImplementedException();
        }
    }
}
