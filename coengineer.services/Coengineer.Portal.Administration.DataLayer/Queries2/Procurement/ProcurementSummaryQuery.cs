using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
                .Include(procurement => procurement.Project)
                .Include(procurement => procurement.Vendor)
                .Include(procurement => procurement.LineItems)
                .Include(procurement => procurement.Currency)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    invoice => invoice.Id.Equals(_criteria.ProcurementId.Value))
                .ConditionalWhere(() => !_criteria.ProcurementStatuses.IsNullOrEmpty(),
                    procurement => procurement.StatusHistories
                        .OrderByDescending(history => history.CreatedOn).Take(1)
                        .Any(history => _criteria.ProcurementStatuses.Contains(history.Status)));

            // Filter by Project Name and Code
            var filteredIds = new List<Guid>();
            if (!string.IsNullOrWhiteSpace(_criteria.ProjectName) ||
                !string.IsNullOrWhiteSpace(_criteria.ProjectCode))
            {
                var projectIds = context.Projects.AsNoTracking()
                    .WherePropertyContains((_criteria.ProjectName, project => project.Name),
                        (_criteria.ProjectCode, project => project.Code))
                    .Select(p => p.Id);

                if (!projectIds.IsNullOrEmpty() && query.Any(p => projectIds.Contains(p.EntityId)))
                {
                    filteredIds.AddRange(query.Where(procurement => projectIds.Contains(procurement.EntityId))
                        .Select(p => p.Id));
                }
            }

            // Filter by Procurement Order No and Description
            if (!string.IsNullOrWhiteSpace(_criteria.OrderNo) ||
                !string.IsNullOrWhiteSpace(_criteria.Description))
            {
                var procurementIds = context.Procurements.AsNoTracking()
                    .WherePropertyContains((_criteria.OrderNo, procurement => procurement.OrderNo),
                        (_criteria.Description, procurement => procurement.Description))
                    .Select(v => v.Id);

                if (!procurementIds.IsNullOrEmpty() && query.Any(p => procurementIds.Contains(p.Id)))
                {
                    filteredIds.AddRange(query.Where(procurement => procurementIds.Contains(procurement.Id))
                        .Select(p => p.Id));
                }
            }

            if (!filteredIds.IsNullOrEmpty())
            {
                query = query.Where(procurement => filteredIds.Contains(procurement.Id));
            }

            // Filter by approval statuses
            if (!_criteria.Statuses.IsNullOrEmpty())
            {
                query = query.Include(procurement => procurement.ApprovalHistories)
                    .Where(procurement => procurement.ApprovalHistories
                        .Where(history =>
                            history.BatchNumber == procurement.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => _criteria.Statuses.Contains(history.EntityStatus)));
            }

            var companyTax = ProcurementListQuery.GetTaxPercentage(context, UserContext);
            var totalLineItemSumFunc = (IEnumerable<ProcurementLineItem> lineItems)
                => lineItems.Sum(item => item.UnitPrice * item.Quantity);

            var summaries = query.OrderByDescending(entity => entity.OrderDate);

            return summaries
                .Select(procurement => new ProcurementDetailSummaryDto()
                {
                    Id = procurement.Id,
                    ProjectName = $"{procurement.Project.Code} - {procurement.Project.Name}",
                    OrderNo = procurement.OrderNo,
                    OrderDate = procurement.OrderDate,
                    DeliveryDate = procurement.DeliveryDate,
                    Description = procurement.Description,
                    SupplierName = procurement.Vendor.Name,
                    CurrencyCode = procurement.Currency.Code,
                    TotalAmount = totalLineItemSumFunc(procurement.LineItems) +
                        (procurement.IsApplyGst ? (companyTax / 100 * totalLineItemSumFunc(procurement.LineItems)) : 0.0M),
                    TotalGst = procurement.IsApplyGst ? (companyTax / 100 * totalLineItemSumFunc(procurement.LineItems)) : 0.0M,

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
        public string ProjectName { get; set; }
        public string ProjectCode { get; set; }
        public string OrderNo { get; set; }
        public string Description { get; set; }
        public Guid? ProcurementId { get; set; }
        public IEnumerable<ApprovalStatus> Statuses { get; set; }
        public IEnumerable<ProcurementStatus> ProcurementStatuses { get; set; }
    }
}
