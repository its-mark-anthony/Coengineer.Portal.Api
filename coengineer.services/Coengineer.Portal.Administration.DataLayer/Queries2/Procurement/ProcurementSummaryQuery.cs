using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementSummaryQuery :
        IDbQuery2<ProcurementDetailSummaryDto, ProcurementSummaryQueryFilter>
    { }

    public class ProcurementSummaryQuery(
        AdministrationDbContext dbContext) :
        DbQueryBase2<ProcurementDetailSummaryDto, ProcurementSummaryQueryFilter>(dbContext),
        IProcurementSummaryQuery
    {
        protected override IQueryable<ProcurementDetailSummaryDto> BuildQuery()
        {
            var context = DbContext as AdministrationDbContext;

            var query = context.Procurements.AsNoTracking()
                .Include(procurement => procurement.LineItems)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    invoice => invoice.Id.Equals(_criteria.ProcurementId.Value));

            var companyTax = ProcurementListQuery.GetTaxPercentage(context, UserContext);

            return query
                .Select(procurement => new ProcurementDetailSummaryDto()
                {
                    OrderNo = procurement.OrderNo,
                    OrderDate = procurement.OrderDate,
                    DeliveryDate = procurement.DeliveryDate,
                    Description = procurement.Description,
                    TotalAmount = procurement.LineItems.Sum(item => item.UnitPrice * item.Quantity) +
                        (procurement.IsApplyGst ? (companyTax / 100 * procurement.LineItems.Sum(item => item.UnitPrice * item.Quantity)) : 0.0M),

                    ApprovalStatus = procurement.ApprovalStatus,
                    ApprovalProcessor = new ApprovalProcessorDto()
                    {
                        IsPendingOnOthers = false,
                        IsUserView = false,
                        IsUnderMyApproval = true
                    }
                });
        }
    }

    public class ProcurementSummaryQueryFilter : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
