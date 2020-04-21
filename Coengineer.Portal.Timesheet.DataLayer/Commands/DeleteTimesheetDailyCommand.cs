using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetDailyCommand : DbCommandBase<TimesheetDaily>
    {
        private readonly TimesheetDaily _payload;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetDailyCommand(TimesheetDaily payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetDaily>> PerformCommandAsync()
        {
            _context.Entry(_payload).Property(timesheetDaily => timesheetDaily.IsDeleted).IsModified = true;
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetDaily>.Error(Resources.TimesheetDailyDeletionError);

            return DbResult<TimesheetDaily>.Success(_payload, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
