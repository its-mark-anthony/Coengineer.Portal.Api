using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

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

            _context.Entry(_payload).Property(property => property.IsDeleted).IsModified = true;
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resources.ApproverDeletionError);

            return DbResult<Approver>.Success(_payload, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
