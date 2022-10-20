using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectDeleteCommand :
        IDbCommand2<ProjectDeleteCommandModel, ProjectDeleteResultModel>
    { }

    public class ProjectDeleteCommand :
        DbCommandBase2<ProjectDeleteCommandModel, ProjectDeleteResultModel>,
        IProjectDeleteCommand
    {
        private Project _project;
        private IEnumerable<EntityModuleApprovalPath> _approvalPaths;

        public ProjectDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);

            await Task.Run(() =>
            {
                if (!_approvalPaths.IsNullOrEmpty())
                    DbContext.RemoveRange(_approvalPaths);

                DbContext.Remove(_project);
            });

            var attachmentList = new List<Attachment>();
            var purchaseOrders = context.ProjectClientEngagementPurchaseOrders
                .AsNoTracking()
                .Include(purchaseOrder => purchaseOrder.ClientEngagement)
                .Include(purchaseOrder => purchaseOrder.Attachments)
                .Where(purchaseOrder => purchaseOrder.ClientEngagement.ProjectId == _cmd.ProjectId)
                .AsEnumerable();

            foreach (var entity in purchaseOrders)
                attachmentList.AddRange(entity.Attachments);

            var contracts = context.ProjectClientEngagementContracts
                .AsNoTracking()
                .Include(contract => contract.ClientEngagement)
                .Include(contract => contract.Attachments)
                .Where(contract => contract.ClientEngagement.ProjectId == _cmd.ProjectId)
                .AsEnumerable();

            foreach (var entity in contracts)
                attachmentList.AddRange(entity.Attachments);

            _result.Attachments = attachmentList;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _project = context.Projects
                .SingleOrDefault(p => p.Id == _cmd.ProjectId);

            _approvalPaths = context.EntityModuleApprovalPaths
                .Where(path => path.EntityId == _project.Id)
                .AsEnumerable();

            return _project != null &&
                !_cmd.ProjectId.Equals(Guid.Empty);
        }
    }

    public class ProjectDeleteCommandModel
    {
        public Guid ProjectId { get; set; }
    }

    public class ProjectDeleteResultModel
    {
        public ICollection<Attachment> Attachments { get; set; }
    }
}
