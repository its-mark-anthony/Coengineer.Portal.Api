using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class DeleteApproverCommand : DbCommandBase<Approver>
    {
        private readonly Approver _payload;
        private readonly UsersDbContext _context;

        public DeleteApproverCommand(Approver payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<Approver>> PerformCommandAsync()
        {
            var deletedEntity = _context.Approvers.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resource.GetString(UserResource.ApproverDeletionError));

            return DbResult<Approver>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
