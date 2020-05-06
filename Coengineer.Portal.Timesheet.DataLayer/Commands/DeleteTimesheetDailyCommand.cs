using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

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
            var deletedEntity = _context.TimesheetDailies.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetDaily>.Error(Resource.GetString(TimesheetResource.TimesheetDailyDeletionError));

            return DbResult<TimesheetDaily>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
