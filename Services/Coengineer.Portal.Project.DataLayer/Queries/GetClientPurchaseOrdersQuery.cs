using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetClientPurchaseOrdersQuery : DbQueryBase<ClientEngagementPurchaseOrder, ClientPurchaseOrderCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetClientPurchaseOrdersQuery(
            ProjectDbContext context,
            Request<ClientPurchaseOrderCriteria> request)
            : base(context.UserContextService, request)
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
