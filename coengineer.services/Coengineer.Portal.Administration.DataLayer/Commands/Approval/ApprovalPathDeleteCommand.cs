using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathDeleteCommand :
        IDbCommand2<ApprovalPathDeleteCommandModel>
    { }

    public class ApprovalPathDeleteCommand :
        DbCommandBase2<ApprovalPathDeleteCommandModel>,
        IApprovalPathDeleteCommand
    {
        private ApprovalPath _approvalPath;

        public ApprovalPathDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_approvalPath));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _approvalPath = context.ApprovalPaths
                .SingleOrDefault(path => path.Id == _cmd.ApprovalPathId);

            return !Equals(_approvalPath, null) &&
                !Equals(_cmd.ApprovalPathId, Guid.Empty);
        }
    }

    public class ApprovalPathDeleteCommandModel
    {
        public Guid? ApprovalPathId { get; set; }
    }
}
