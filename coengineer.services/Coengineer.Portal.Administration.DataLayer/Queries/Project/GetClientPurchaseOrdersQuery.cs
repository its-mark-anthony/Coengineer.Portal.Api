using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetClientPurchaseOrdersQuery : DbQueryBase<ProjectClientEngagementPurchaseOrder, ProjectClientPurchaseOrderCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetClientPurchaseOrdersQuery(
            AdministrationDbContext context,
            Request<ProjectClientPurchaseOrderCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ProjectClientEngagementPurchaseOrder>> PerformQueryAsync()
        {
            var query = _context.ProjectClientEngagementPurchaseOrders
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
                    new OrderByCollection<ProjectClientEngagementPurchaseOrder>(
                        SortOrder.Ascending,
                        purchaseOrder => purchaseOrder.ClientEngagement.CreatedOn));

            return await Task.Run(() => query);
        }
    }
}
