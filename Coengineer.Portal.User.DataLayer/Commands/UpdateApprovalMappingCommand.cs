using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class UpdateApprovalMappingCommand : DbCommandBase<ApprovalMapping>
    {
        private readonly ApprovalMapping _payload;
        private readonly UsersDbContext _context;

        public UpdateApprovalMappingCommand(ApprovalMapping payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalMapping>> PerformCommandAsync()
        {
            var updateResult = _context.ApprovalMappings.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalMapping>.Error(Resources.ApprovalMappingUpdateError);

            return DbResult<ApprovalMapping>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
