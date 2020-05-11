using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class DeleteTimeoffApprovalHistoryCommand : DbCommandBase<TimeoffApprovalHistory>
    {
        private readonly TimeoffApprovalHistory _payload;
        private readonly TimeoffDbContext _context;

        public DeleteTimeoffApprovalHistoryCommand(TimeoffApprovalHistory payload, TimeoffDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimeoffApprovalHistory>> PerformCommandAsync()
        {
            var deletedEntity = _context.TimeoffApprovalHistories.Remove(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<TimeoffApprovalHistory>.Error(Resource.GetString(TimeoffResource.TimeoffApprovalHistoryDeletionError));

            return DbResult<TimeoffApprovalHistory>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation here
            return true;
        }
    }
}
