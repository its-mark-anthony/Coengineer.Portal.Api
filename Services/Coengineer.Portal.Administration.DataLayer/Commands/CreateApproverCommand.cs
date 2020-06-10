using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CreateApproverCommand : DbCommandBase<Approver>
    {
        private readonly Approver _payload;
        private readonly AdministrationDbContext _context;

        public CreateApproverCommand(AdministrationDbContext context, Approver payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<Approver>> PerformCommandAsync()
        {
            var addResult = await _context.Approvers.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resource.GetString(AdministrationResource.ApproverCreationError));

            return DbResult<Approver>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
