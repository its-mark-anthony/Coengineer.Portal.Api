using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class CreateTimesheetApprovalHistoryCommand : DbCommandBase<TimesheetApprovalHistory>
    {
        private readonly TimesheetApprovalHistory _payload;
        private readonly TimesheetsDbContext _context;

        public CreateTimesheetApprovalHistoryCommand(TimesheetsDbContext context, TimesheetApprovalHistory payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<TimesheetApprovalHistory>> PerformCommandAsync()
        {
            var addResult = await _context.TimesheetApprovalHistories.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetApprovalHistory>.Error(
                    Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError));

            return DbResult<TimesheetApprovalHistory>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
