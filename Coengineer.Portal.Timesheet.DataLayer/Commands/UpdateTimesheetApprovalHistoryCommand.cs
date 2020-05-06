using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class UpdateTimesheetApprovalHistoryCommand : DbCommandBase<TimesheetApprovalHistory>
    {
        private readonly TimesheetApprovalHistory _payload;
        private readonly TimesheetsDbContext _context;

        public UpdateTimesheetApprovalHistoryCommand(TimesheetApprovalHistory payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<TimesheetApprovalHistory>> PerformCommandAsync()
        {
            var updateResult = _context.TimesheetApprovalHistories.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetApprovalHistory>.Error(Resource.GetString(TimesheetResource.TimesheetApprovalHistoryUpdateError));

            return DbResult<TimesheetApprovalHistory>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
