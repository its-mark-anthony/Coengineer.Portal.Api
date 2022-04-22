using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientPurchaseOrderUpdateCommand :
        IDbCommand2<ProjectClientPurchaseOrderUpdateCommandModel, ProjectClientEngagementPurchaseOrder>
    { }

    public class ProjectClientPurchaseOrderUpdateCommand :
        DbCommandBase2<ProjectClientPurchaseOrderUpdateCommandModel, ProjectClientEngagementPurchaseOrder>,
        IProjectClientPurchaseOrderUpdateCommand
    {
        private ProjectClientEngagementPurchaseOrder _purchaseOrder;

        public ProjectClientPurchaseOrderUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _purchaseOrder.PurchaseOrderNo = _cmd.PurchaseOrderNo;
            _purchaseOrder.Description = _cmd.Description;
            _purchaseOrder.OrderDate = _cmd.OrderDate;
            _purchaseOrder.DueDate = _cmd.DueDate;
            _purchaseOrder.OrderValue = _cmd.OrderValue;
            _purchaseOrder.Status = _cmd.Status;

            await Task.Run(() => DbContext.UpdateRange(_purchaseOrder));
            _result = _purchaseOrder;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _purchaseOrder = context.ProjectClientEngagementPurchaseOrders
                .Include(purchaseOrder =>purchaseOrder.Attachments)
                .SingleOrDefault(purchaseOrder => purchaseOrder.Id == _cmd.PurchaseOrderId);

            return _purchaseOrder != null &&
                !_cmd.PurchaseOrderId.Equals(Guid.Empty);
        }
    }

    public class ProjectClientPurchaseOrderUpdateCommandModel
    {
        public Guid PurchaseOrderId { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string Description { get; set; }
        public Instant OrderDate { get; set; }
        public Instant? DueDate { get; set; }
        public decimal OrderValue { get; set; }
        public ActionStatus Status { get; set; }
    }
}
