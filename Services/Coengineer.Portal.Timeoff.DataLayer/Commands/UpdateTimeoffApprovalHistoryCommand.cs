using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class UpdateTimeoffApprovalHistoryCommand : DbCommandBase<TimeoffApprovalHistory>
    {
        private readonly TimeoffApprovalHistory _payload;
        private readonly TimeoffDbContext _context;

        public UpdateTimeoffApprovalHistoryCommand(TimeoffDbContext context, TimeoffApprovalHistory payload)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimeoffApprovalHistory>> PerformCommandAsync()
        {
            var updatedProject = _context.TimeoffApprovalHistories.Update(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<TimeoffApprovalHistory>.Error(Resource.GetString(TimeoffResource.TimeoffApprovalHistoryUpdateError));

            return DbResult<TimeoffApprovalHistory>.Success(updatedProject.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation of data once confirmed
            return true;
        }
    }
}
