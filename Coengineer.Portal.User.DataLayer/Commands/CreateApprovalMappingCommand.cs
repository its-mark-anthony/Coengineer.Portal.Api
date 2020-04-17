using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class CreateApprovalMappingCommand : DbCommandBase<ApprovalMapping>
    {
        private readonly ApprovalMapping _payload;
        private readonly UsersDbContext _context;

        public CreateApprovalMappingCommand(ApprovalMapping payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalMapping>> PerformCommandAsync()
        {
            var addResult = await _context.ApprovalMappings.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalMapping>.Error(Resources.ApprovalMappingCreationError);

            return DbResult<ApprovalMapping>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
