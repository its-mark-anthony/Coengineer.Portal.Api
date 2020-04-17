using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class UpdateApproverCommand : DbCommandBase<Approver>
    {
        private readonly Approver _payload;
        private readonly UsersDbContext _context;

        public UpdateApproverCommand(Approver payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<Approver>> PerformCommandAsync()
        {
            var updateResult = _context.Approvers.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resources.ApproverUpdateError);

            return DbResult<Approver>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
