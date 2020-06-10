using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetDailiesCommand : DbCommandBase<TimesheetDaily>
    {
        private readonly TimesheetsDbContext _context;
        private readonly IEnumerable<TimesheetDaily> _payloads;

        public DeleteTimesheetDailiesCommand(
            TimesheetsDbContext context,
            IEnumerable<TimesheetDaily> payloads)
        {
            _payloads = payloads;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetDaily>> PerformCommandAsync()
        {
            _context.TimesheetDailies.RemoveRange(_payloads);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<TimesheetDaily>.Error(Resource.GetString(TimesheetResource.TimesheetDailyDeletionError));
            return DbResult<TimesheetDaily>.Success(null, 0);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
