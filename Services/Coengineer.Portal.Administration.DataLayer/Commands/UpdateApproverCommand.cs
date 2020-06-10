using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UpdateApproverCommand : DbCommandBase<Approver>
    {
        private readonly Approver _payload;
        private readonly AdministrationDbContext _context;

        public UpdateApproverCommand(AdministrationDbContext context, Approver payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<Approver>> PerformCommandAsync()
        {
            var updateResult = _context.Approvers.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resource.GetString(AdministrationResource.ApproverUpdateError));

            return DbResult<Approver>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
