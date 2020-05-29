using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class DeleteApprovalPathCommand : DbCommandBase<ApprovalPath>
    {
        private readonly ApprovalPath _payload;
        private readonly AdministrationDbContext _context;

        public DeleteApprovalPathCommand(ApprovalPath payload, AdministrationDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalPath>> PerformCommandAsync()
        {
            var deletedEntity = _context.ApprovalPaths.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalPath>.Error(Resource.GetString(UserResource.ApprovalPathDeletionError));

            return DbResult<ApprovalPath>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
