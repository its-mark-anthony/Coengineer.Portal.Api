using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class DeleteApprovalPathCommand : DbCommandBase<ApprovalPath>
    {
        private readonly Guid _payloadId;
        private readonly ApproversDbContext _context;

        public DeleteApprovalPathCommand(Guid payloadId, ApproversDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalPath>> PerformCommandAsync()
        {
            var entityForDeletion = _context.ApprovalPaths.FirstOrDefaultAsync(approvalPath => !approvalPath.IsDeleted && approvalPath.Id == _payloadId);
            entityForDeletion.Result.IsDeleted = true;
            var resultEntity = _context.ApprovalPaths.Update(entityForDeletion.Result);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalPath>.Error(Resources.ApprovalPathDeletionError);

            return DbResult<ApprovalPath>.Success(resultEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
