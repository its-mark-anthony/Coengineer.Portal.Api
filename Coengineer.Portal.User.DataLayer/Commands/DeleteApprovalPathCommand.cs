using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class DeleteApprovalPathCommand : DbCommandBase<ApprovalPath>
    {
        private readonly ApprovalPath _payload;
        private readonly UsersDbContext _context;

        public DeleteApprovalPathCommand(ApprovalPath payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalPath>> PerformCommandAsync()
        {
            _context.Entry(_payload).Property(property => property.IsDeleted).IsModified = true;
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalPath>.Error(Resources.ApprovalPathDeletionError);

            return DbResult<ApprovalPath>.Success(_payload, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
