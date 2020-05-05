using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class CreateTimesheetDailyCommand : DbCommandBase<TimesheetDaily>
    {
        private readonly TimesheetsDbContext _context;
        private readonly TimesheetDaily _payload;

        public CreateTimesheetDailyCommand(TimesheetsDbContext context, TimesheetDaily payload)
        {
            _context = context;
            _payload = payload;
        }

        protected override async Task<DbResult<TimesheetDaily>> PerformCommandAsync()
        {
            var addResult = await _context.TimesheetDailies.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetDaily>.Error(Resource.GetString(TimesheetResource.TimesheetDailyCreationError));

            return DbResult<TimesheetDaily>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
