using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetApprovalHistoryCommand : DbCommandBase<TimesheetApprovalHistory>
    {
        private readonly TimesheetApprovalHistory _payload;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetApprovalHistoryCommand(TimesheetApprovalHistory payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<TimesheetApprovalHistory>> PerformCommandAsync()
        {
            var deletedEntity = _context.TimesheetApprovalHistories.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetApprovalHistory>.Error(Resource.GetString(TimesheetResource.TimesheetApprovalHistoryDeletionError));

            return DbResult<TimesheetApprovalHistory>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
