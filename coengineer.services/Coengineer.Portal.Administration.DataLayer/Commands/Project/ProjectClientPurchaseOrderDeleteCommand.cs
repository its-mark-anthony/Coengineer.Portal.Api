using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientPurchaseOrderDeleteCommand :
        IDbCommand2<ProjectClientPurchaseOrderDeleteCommandModel, ProjectClientEngagementPurchaseOrder>
    { }

    public class ProjectClientPurchaseOrderDeleteCommand :
        DbCommandBase2<ProjectClientPurchaseOrderDeleteCommandModel, ProjectClientEngagementPurchaseOrder>,
        IProjectClientPurchaseOrderDeleteCommand
    {
        private ProjectClientEngagementPurchaseOrder _purchaseOrder;

        public ProjectClientPurchaseOrderDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_purchaseOrder));

            _result = _purchaseOrder;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _purchaseOrder = context.ProjectClientEngagementPurchaseOrders
                .Include(purchaseOrder => purchaseOrder.Attachments)
                .SingleOrDefault(purchaseOrder => purchaseOrder.Id == _cmd.PurchaseOrderId);

            return _purchaseOrder != null &&
                !_cmd.PurchaseOrderId.Equals(Guid.Empty);
        }
    }

    public class ProjectClientPurchaseOrderDeleteCommandModel
    {
        public Guid PurchaseOrderId { get; set; }
    }
}
