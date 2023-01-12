using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathItemDeleteCommand :
        IDbCommand2<ApprovalPathItemDeleteCommandModel>
    { }

    public class ApprovalPathItemDeleteCommand :
        DbCommandBase2<ApprovalPathItemDeleteCommandModel>,
        IApprovalPathItemDeleteCommand
    {
        private ApprovalPathItem _approvalPathItem;

        public ApprovalPathItemDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_approvalPathItem));

            var context = (DbContext as AdministrationDbContext);
            var approvalPaths = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                .SingleOrDefault(path => path.Id == _cmd.ApprovalPathId);

            // Update Sequence
            var sequenceNumber = 0;
            var approvalPathItems = approvalPaths.ApprovalPathItems
                .Where(approvalPathItem => approvalPathItem.IsActive && !approvalPathItem.Id.Equals(_approvalPathItem.Id))
                .Select(approvalPathItem =>
                {
                    approvalPathItem.ApprovalOrderNumber = ++sequenceNumber;
                    return approvalPathItem;
                });

            await Task.Run(() => { DbContext.UpdateRange(approvalPathItems); });
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _approvalPathItem = context.ApprovalPathItems
                .SingleOrDefault(item => item.Id == _cmd.ApprovalPathItemId &&
                    item.ApprovalPathId == _cmd.ApprovalPathId);

            return !Equals(_approvalPathItem, null) &&
                !Equals(_cmd.ApprovalPathItemId, Guid.Empty) &&
                !Equals(_cmd.ApprovalPathId, Guid.Empty);
        }
    }

    public class ApprovalPathItemDeleteCommandModel
    {
        public Guid? ApprovalPathItemId { get; set; }
        public Guid? ApprovalPathId { get; set; }
    }
}
