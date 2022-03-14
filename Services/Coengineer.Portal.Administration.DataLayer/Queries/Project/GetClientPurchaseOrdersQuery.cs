using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetClientPurchaseOrdersQuery : DbQueryBase<ClientEngagementPurchaseOrder, ClientPurchaseOrderCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetClientPurchaseOrdersQuery(
            AdministrationDbContext context,
            Request<ClientPurchaseOrderCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ClientEngagementPurchaseOrder>> PerformQueryAsync()
        {
            var query = _context.ClientEngagementPurchaseOrders
                .Include(purchaseOrder => purchaseOrder.ClientEngagement)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    purchaseOrder => purchaseOrder.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    purchaseOrder => purchaseOrder.ClientEngagement.ProjectId.Equals(Criteria.ProjectId.Value))
                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    purchaseOrder => Criteria.Statuses.Contains(purchaseOrder.Status))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(Criteria.PurchaseOrderNo) ||
                    !string.IsNullOrWhiteSpace(Criteria.Description),
                    (Criteria.PurchaseOrderNo, purchaseOrder => purchaseOrder.PurchaseOrderNo),
                    (Criteria.Description, purchaseOrder => purchaseOrder.Description))

                .IncludeOrderByCollection(
                    new OrderByCollection<ClientEngagementPurchaseOrder>(
                        SortOrder.Ascending,
                        purchaseOrder => purchaseOrder.ClientEngagement.CreatedOn));

            return await System.Threading.Tasks.Task.Run(() => query);
        }
    }
}
