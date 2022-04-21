using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientPurchaseOrderListQuery :
        IDbQuery2<ProjectClientPurchaseOrderDto, ProjectClientPurchaseOrderListCriteria>
    { }

    public class ProjectClientPurchaseOrderListQuery :
        DbQueryBase2<ProjectClientPurchaseOrderDto, ProjectClientPurchaseOrderListCriteria>,
        IProjectClientPurchaseOrderListQuery
    {
        public ProjectClientPurchaseOrderListQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProjectClientPurchaseOrderDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ProjectClientEngagementPurchaseOrders
                .Include(purchaseOrder => purchaseOrder.ClientEngagement)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    purchaseOrder => purchaseOrder.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    purchaseOrder => purchaseOrder.ClientEngagement.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    purchaseOrder => _criteria.Statuses.Contains(purchaseOrder.Status))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.PurchaseOrderNo) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.PurchaseOrderNo, purchaseOrder => purchaseOrder.PurchaseOrderNo),
                    (_criteria.Description, purchaseOrder => purchaseOrder.Description));

            return query
                .OrderBy(entity => entity.ClientEngagement.CreatedOn)
                .Select(entity => new ProjectClientPurchaseOrderDto
                {
                    Id = entity.Id,
                    ClientEngagementId = entity.ClientEngagementId,
                    PurchaseOrderNo = entity.PurchaseOrderNo,
                    Description = entity.Description,
                    OrderDate = entity.OrderDate,
                    DueDate = entity.DueDate,
                    OrderValue = entity.OrderValue,
                    Status = entity.Status,
                });
        }
    }

    public class ProjectClientPurchaseOrderListCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string Description { get; set; }
        public IEnumerable<ActionStatus> Statuses { get; set; }
    }
}
