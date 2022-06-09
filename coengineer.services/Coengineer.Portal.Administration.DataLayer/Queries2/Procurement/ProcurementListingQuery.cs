using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementListingQuery :
        IDbQuery2<ProcurementSummaryDto, ProcurementListingCriteria>
    { }

    public class ProcurementListingQuery :
        DbQueryBase2<ProcurementSummaryDto, ProcurementListingCriteria>,
        IProcurementListingQuery
    {
        public ProcurementListingQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Procurements
                .Include(procurement => procurement.ProcurementLineItems)
                .Include(procurement => procurement.ApprovalHistories)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    procurement => procurement.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.OrderNo) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.OrderNo, procurement => procurement.OrderNo),
                    (_criteria.Description, procurement => procurement.Description))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    procurement => procurement.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    procurement => procurement.EntityType.Equals(_criteria.EntityType.Value))
                .WherePropertyExists(_criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .WherePropertyExists(_criteria.EntityIds,
                    (source => source.EntityId, targetId => targetId));

            var summary = query
                .AsEnumerable()
                .OrderByDescending(entity => entity.CreatedOn)
                .Select(entity => new ProcurementSummaryDto
                {
                    Id = entity.Id,
                    OrderNo = entity.OrderNo,
                    TotalAmount = GetTotalAmount(entity),
                    OrderDate = entity.OrderDate,
                    DeliveryDate = entity.DeliveryDate,
                    Description = entity.Description,
                    EntityId = entity.EntityId,
                    EntityType = entity.EntityType,
                    ApprovalStatus = entity.Status,
                });

            if (!_criteria.Statuses.IsNullOrEmpty())
            {
                summary = summary
                    .Where(entity => _criteria.Statuses.Contains(entity.ApprovalStatus));
            }

            return summary.AsQueryable();
        }

        private decimal GetTotalAmount(Procurement procurement)
        {
            return procurement.ProcurementLineItems?
                .Sum(details => details.UnitPrice * details.Quantity) ?? 0M;
        }
    }

    public class ProcurementListingCriteria : BaseFilterCriteria
    {
        public IEnumerable<Guid> EntityIds { get; set; }

        public string OrderNo { get; set; }

        public string Description { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }
    }
}
