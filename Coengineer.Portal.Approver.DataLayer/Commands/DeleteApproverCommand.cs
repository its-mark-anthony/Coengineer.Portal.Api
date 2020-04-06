using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class DeleteApproverCommand : DbCommandBase<Approver>
    {
        private readonly Guid _payloadId;
        private readonly ApproversDbContext _context;

        public DeleteApproverCommand(Guid payloadId, ApproversDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<DbResult<Approver>> PerformCommandAsync()
        {
            var entityForDeletion = _context.Approvers.FirstOrDefaultAsync(approver => !approver.IsDeleted && approver.Id == _payloadId);
            entityForDeletion.Result.IsDeleted = true;
            var resultEntity = _context.Approvers.Update(entityForDeletion.Result);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resources.ApproverDeletionError);

            return DbResult<Approver>.Success(resultEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
