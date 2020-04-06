using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class CreateApproverCommand : DbCommandBase<Approver>
    {
        private readonly Approver _payload;
        private readonly ApproversDbContext _context;

        public CreateApproverCommand(Approver payload, ApproversDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<Approver>> PerformCommandAsync()
        {
            var addResult = await _context.Approvers.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resources.ApproverCreationError);

            return DbResult<Approver>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
