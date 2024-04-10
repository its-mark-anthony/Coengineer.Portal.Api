using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceListQuery :
        IDbQuery2<InvoiceDto, InvoiceListCriteria>
    { }

    public class InvoiceListQuery :
        DbQueryBase2<InvoiceDto, InvoiceListCriteria>,
        IInvoiceListQuery
    {
        public InvoiceListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<InvoiceDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Invoices.AsNoTracking()
                .Include(invoice => invoice.Project)
                .Include(invoice => invoice.LineItems)
                    .ThenInclude(invoice => invoice.Item)
                .Include(invoice => invoice.ApprovalHistories)
                    .ThenInclude(history => history.ApprovalStatuses)
                .Include(invoice => invoice.EntityModuleApprovalPaths)
                    .ThenInclude(module => module.ApprovalPath)
                        .ThenInclude(path => path.ApprovalPathItems)
                            .ThenInclude(item => item.ApprovalPathItemStatuses)
                .Include(invoice => invoice.Contact)
                .Include(invoice => invoice.Vendor)
                .Include(invoice => invoice.Attachments)
                .Include(invoice => invoice.StatusHistories)

                // Apply filter on deleted entities
                .Where(invoice => _criteria.ShowDeleted.HasValue &&
                                  _criteria.ShowDeleted.Value ||
                    !invoice.IsDeleted)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.OrderReference) ||
                    !string.IsNullOrWhiteSpace(_criteria.Title) ||
                    !string.IsNullOrWhiteSpace(_criteria.InvoiceNo) ||
                    !string.IsNullOrWhiteSpace(_criteria.InvoiceTo),
                    (_criteria.OrderReference, invoice => invoice.OrderReference),
                    (_criteria.Title, invoice => invoice.Title),
                    (_criteria.InvoiceNo, invoice => invoice.InvoiceNo),
                    (_criteria.InvoiceTo, invoice => invoice.InvoiceTo))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    invoice => invoice.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.InvoiceDate.HasValue,
                    invoice => invoice.InvoiceDate.Equals(_criteria.InvoiceDate.Value.ToDateOnly()))
                .ConditionalWhere(() => _criteria.PaymentDate.HasValue,
                    invoice => invoice.PaymentDate.Equals(_criteria.PaymentDate.Value.ToDateOnly()))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    invoice => invoice.EntityType.Equals(_criteria.EntityType.Value))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    procurement => procurement.StatusHistories
                        .OrderByDescending(history => history.CreatedOn).Take(1)
                        .Any(history => _criteria.Statuses.Contains(history.Status)))
                .ConditionalWhere(() => !_criteria.ApprovalStatuses.IsNullOrEmpty(),
                    procurement => procurement.ApprovalHistories
                        .Where(history =>
                            history.BatchNumber == procurement.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => _criteria.ApprovalStatuses.Contains(history.EntityStatus)))
                .OrderBy(entity => entity.OrderReference)
                .OrderBy(entity => entity.CreatedOn);

            var currentUserApprover = context.Approvers
                .AsNoTracking()
                .FirstOrDefault(entity => entity.UserId.Equals(UserContext.UserId));

            var currentUserApprovalPath = context.ApprovalPaths
                .AsNoTracking()
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .AsEnumerable();

            var taxPercentage = GetTaxPercentage();
            return query
                .OrderBy(entity => entity.InvoiceNo)
                .Select(entity => InvoiceMapping.MapToInvoiceDto(
                    entity, currentUserApprover, currentUserApprovalPath, taxPercentage, UserContext));
        }

        private decimal GetTaxPercentage()
        {
            var taxPercent = 0M;
            string taxPercentage = string.Empty;
            var context = (DbContext as AdministrationDbContext);
            var coreSettingsCategories = context.CoreSettingCategories
                .AsNoTracking()
                .Include(categories => categories.CoreSettings)
                .Where(categories => categories.EntityType == EntityType.Company)
                .AsEnumerable();
            if (coreSettingsCategories == null) { return taxPercent; }

            CoreSetting coreSetting = null;
            foreach (var category in coreSettingsCategories)
            {
                coreSetting = category.CoreSettings.SingleOrDefault(coreSetting =>
                    coreSetting.Code.Equals(SettingConstants.CompanyProcurementDefaultTaxPercentage));
                if (coreSetting != null)
                    break;
            }

            taxPercentage = context.UserSettings
                    .SingleOrDefault(settings => settings.UserId == UserContext.UserId &&
                        settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            if (string.IsNullOrWhiteSpace(taxPercentage))
                taxPercentage = context.CompanySettings
                        .SingleOrDefault(settings => settings.CompanyId == UserContext.CompanyId &&
                            settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            if (string.IsNullOrWhiteSpace(taxPercentage))
                taxPercentage = coreSetting.DefaultValue;

            decimal.TryParse(taxPercentage, out taxPercent);
            return taxPercent;
        }
    }

    public class InvoiceListCriteria : BaseFilterCriteria
    {
        public bool IncludeDetails { get; set; }

        public bool? ShowDeleted { get; set; }

        public string OrderReference { get; set; }

        public string Title { get; set; }

        public string InvoiceNo { get; set; }

        public string InvoiceTo { get; set; }

        public Instant? InvoiceDate { get; set; }

        public Instant? PaymentDate { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<InvoiceStatus> Statuses { get; set; }

        public IEnumerable<ApprovalStatus> ApprovalStatuses { get; set; }
    }
}
