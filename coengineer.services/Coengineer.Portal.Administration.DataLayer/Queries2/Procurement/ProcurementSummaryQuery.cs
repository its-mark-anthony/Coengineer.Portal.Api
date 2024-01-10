using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementSummaryQuery :
        IDbQuery2<ProcurementDetailSummaryDto, ProcurementSummaryQueryFilter>
    { }

    public class ProcurementSummaryQuery :
        DbQueryBase2<ProcurementDetailSummaryDto, ProcurementSummaryQueryFilter>,
        IProcurementSummaryQuery
    {
        public ProcurementSummaryQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementDetailSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Procurements.AsNoTracking()
                .Include(procurement => procurement.Project)
                .Include(procurement => procurement.LineItems)
                .Include(procurement => procurement.ApprovalHistories)
                    .ThenInclude(history => history.ApprovalStatuses)
                .Include(procurement => procurement.EntityModuleApprovalPaths)
                    .ThenInclude(module => module.ApprovalPath)
                        .ThenInclude(path => path.ApprovalPathItems)
                            .ThenInclude(item => item.ApprovalPathItemStatuses)
                .Include(procurement => procurement.Attachments)
                .Include(procurement => procurement.Vendor)
                .Include(procurement => procurement.Currency)
                .Include(procurement => procurement.Requestors)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    invoice => invoice.Id.Equals(_criteria.ProcurementId.Value));

            return query
                .Select(entity => new ProcurementDetailSummaryDto()
                {
                    TotalAmount = entity.LineItems.Sum(item => item.UnitPrice * item.Quantity)
                });
        }
    }

    public class ProcurementSummaryQueryFilter : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
