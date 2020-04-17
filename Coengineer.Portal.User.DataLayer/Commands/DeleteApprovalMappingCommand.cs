using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class DeleteApprovalMappingCommand : DbCommandBase<ApprovalMapping>
    {
        private readonly ApprovalMapping _payload;
        private readonly UsersDbContext _context;

        public DeleteApprovalMappingCommand(ApprovalMapping payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalMapping>> PerformCommandAsync()
        {
            _context.Entry(_payload).Property(property => property.IsDeleted).IsModified = true;
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalMapping>.Error(Resources.ApprovalMappingDeletionError);

            return DbResult<ApprovalMapping>.Success(_payload, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
