using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class CreateApprovalPathCommand : DbCommandBase<ApprovalPath>
    {
        private readonly ApprovalPath _payload;
        private readonly UsersDbContext _context;

        public CreateApprovalPathCommand(ApprovalPath payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalPath>> PerformCommandAsync()
        {
            var addResult = await _context.ApprovalPaths.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalPath>.Error(Resource.GetString(UserResource.ApprovalPathCreationError));

            return DbResult<ApprovalPath>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
