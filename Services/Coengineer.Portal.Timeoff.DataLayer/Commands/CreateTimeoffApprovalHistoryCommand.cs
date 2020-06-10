using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class CreateTimeoffApprovalHistory : DbCommandBase<TimeoffApprovalHistory>
    {
        private readonly TimeoffApprovalHistory _payload;
        private readonly TimeoffDbContext _context;

        public CreateTimeoffApprovalHistory(TimeoffDbContext context, TimeoffApprovalHistory payload)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimeoffApprovalHistory>> PerformCommandAsync()
        {
            var createResult = await _context.TimeoffApprovalHistories.AddAsync(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<TimeoffApprovalHistory>.Error(Resource.GetString(TimeoffResource.TimeoffApprovalHistoryCreationError));

            return DbResult<TimeoffApprovalHistory>.Success(createResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add the proper validations here
            return true;
        }
    }
}
