using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementListQuery :
        IDbQuery2<ProcurementDto, ProcurementListCriteria>
    { }

    public class ProcurementListQuery :
        DbQueryBase2<ProcurementDto, ProcurementListCriteria>,
        IProcurementListQuery
    {
        public ProcurementListQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {  }

        protected override IQueryable<ProcurementDto> BuildQuery()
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
                .Include(procurement => procurement.VendorInvoices)
                .Include(procurement => procurement.StatusHistories)
                .Include(procurement => procurement.Dockets)
                .Include(procurement => procurement.Invoices)
                .ConditionalInclude(() => _criteria.IncludeDetails,
                    procurement => procurement.Contact)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    procurement => procurement.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.ProjectIds.IsNullOrEmpty(),
                    procurement => _criteria.ProjectIds.Contains(procurement.EntityId))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    procurement => procurement.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    procurement => procurement.EntityType.Equals(_criteria.EntityType.Value))
                .WherePropertyExists(_criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .ConditionalWhere(() => _criteria.Period != null && _criteria.Period.StartDate.HasValue && _criteria.Period.EndDate.HasValue,
                    procurement => procurement.OrderDate >= _criteria.Period.StartDate.Value && _criteria.Period.EndDate.Value >= procurement.OrderDate ||
                                   procurement.DeliveryDate >= _criteria.Period.StartDate.Value && _criteria.Period.EndDate.Value >= procurement.DeliveryDate)
                .ConditionalWhere(() => !_criteria.ProcurementStatuses.IsNullOrEmpty(),
                    procurement => procurement.StatusHistories
                        .OrderByDescending(history => history.CreatedOn).Take(1)
                        .Any(history => _criteria.ProcurementStatuses.Contains(history.Status)))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    procurement => procurement.ApprovalHistories
                        .Where(history =>
                            history.BatchNumber == procurement.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => _criteria.Statuses.Contains(history.EntityStatus)));

            var filteredIds = new List<Guid>();

            // Filter by Project Name and Code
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

            // Filter by Vendor Supplier Reference
            if (!string.IsNullOrWhiteSpace(_criteria.SupplierName))
            {
                var vendorsId = context.ProcurementVendors.AsNoTracking()
                    .WherePropertyContains((_criteria.SupplierName, vendor => vendor.Name))
                    .Select(v => v.Id);

                if (!vendorsId.IsNullOrEmpty() && query.Any(p => vendorsId.Contains(p.VendorId)))
                {
                    filteredIds.AddRange(query.Where(procurement => vendorsId.Contains(procurement.VendorId))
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

            var lineItems = query.SelectMany(procurement =>
                procurement.LineItems.Select(item => item.ItemId))
                .ToList();

            var projectBudgets = context.ProjectBudgets.AsNoTracking()
                .Where(budget => lineItems.Any(itemId => itemId == budget.Id))
                .Select(budget => new ProjectBudgetDto
                {
                    Id = budget.Id,
                    Code = budget.Code,
                    Name = budget.Name,
                }).ToList();

            var taxPercentage = GetTaxPercentage(context, UserContext);
            var summary = query
                .OrderByDescending(entity => entity.OrderDate)
                .Select(entity => MapToProcurementDto(entity, taxPercentage,
                    currentUserApprover, currentUserApprovalPath, projectBudgets, UserContext));

            return summary;
        }

        private static ProcurementDto MapToProcurementDto(
            Procurement entity,
            decimal taxPercentage,
            Approver currentUserApprover,
            IEnumerable<ApprovalPath> usersApprovalPaths,
            IEnumerable<ProjectBudgetDto> projectBudgets,
            IUserContext userContext)
        {
            return new ProcurementDto()
            {
                Id = entity.Id,
                OrderNo = entity.OrderNo,
                IsApplyGst = entity.IsApplyGst,
                OrderDate = entity.OrderDate,
                DeliveryDate = entity.DeliveryDate,
                Description = entity.Description,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                TaxPercent = taxPercentage,
                RequestorUserIds = !entity.Requestors.IsNullOrEmpty() ?
                    entity.Requestors?.Where(r => r.UserId.HasValue).Select(r => r.UserId.Value) : null,
                Currency = CurrencyMapping.MapToCurrencyDto(entity.Currency),
                UnitOfMeasurement = entity.UnitOfMeasurement,
                ProcurementStatus = entity.StatusHistories.Any() ? entity.StatusHistories
                        .OrderByDescending(history => history.CreatedOn).Take(1)
                        .FirstOrDefault().Status : null,
                LineItems = entity.LineItems?
                    .OrderBy(item => item.CreatedOn)
                    .Select(lineItem => ProcurementMapping.MapToProcurementLineItemDto(projectBudgets, lineItem))
                    .ToArray(),
                Contact = ProcurementMapping.MapToProcurementContactDto(entity.Contact),
                Vendor = ProcurementMapping.MapToProcurementVendorDto(entity.Vendor),
                VendorInvoices = entity.VendorInvoices?
                    .Select(ProcurementMapping.MapToVendorInvoicesDto)
                    .ToArray(),
                Dockets = entity.Dockets?
                    .Select(ProcurementMapping.MapToDocketsDto)
                    .ToArray(),
                Invoices = entity.Invoices?
                    .Select(ProcurementMapping.MapToInvoicesDto)
                    .ToArray(),
                Attachments = entity.Attachments?.Select(attachment => new AttachmentDto
                {
                    Id = attachment.Id,
                    FileName = attachment.FileName,
                    EntityId = attachment.EntityId,
                    EntityType = attachment.EntityType,
                    FileUrl = attachment.FileUrl,
                    SavedFileName = attachment.SavedFileName,
                }).ToArray(),
                ApproverSubStatuses = entity.EntityModuleApprovalPaths
                    .Where(projectPath => projectPath.TargetEntityType == EntityType.Procurement)
                    .SelectMany(projectPath => projectPath.ApprovalPath.ApprovalPathItems)
                    .Where(pathItem => pathItem.ApproverId == entity.LatestHistory?.NextApproverId)
                    .SelectMany(pathItem => pathItem.ApprovalPathItemStatuses)
                    .Select(pathItem => pathItem.SubStatus).Any() ?
                entity.EntityModuleApprovalPaths
                    .Where(projectPath => projectPath.TargetEntityType == EntityType.Procurement)
                    .SelectMany(projectPath => projectPath.ApprovalPath.ApprovalPathItems)
                    .Where(pathItem => pathItem.ApproverId == entity.LatestHistory?.NextApproverId)
                    .SelectMany(pathItem => pathItem.ApprovalPathItemStatuses)
                    .OrderBy(pathItem => pathItem.CreatedOn)
                    .Select(pathItem => new ApproverSubStatusesDto
                    {
                        Id = pathItem.Id,
                        SubStatus = pathItem.SubStatus,
                    }).ToList() : null,
                ApprovalProcessor = new ApprovalProcessorDto()
                {
                    PreviousApprover = entity.LatestHistory?.Approver?.GenerateDisplayName(),
                    PreviousApproverId = entity.LatestHistory?.Approver?.Id,
                    NextApprover = entity.LatestHistory?.NextApprover,
                    NextApproverId = entity.LatestHistory?.NextApproverId,
                    IsPendingOnOthers = entity.LatestHistory?.NextApproverId != null ?
                                    currentUserApprover != null && currentUserApprover.Id != entity.LatestHistory?.NextApproverId :
                                    entity.ApprovalStatus == ApprovalStatus.WaitingForApproval && currentUserApprover != null &&
                                    currentUserApprover.Id != entity.LatestHistory?.Approver?.Id,
                    IsUnderMyApproval = usersApprovalPaths.Any(path =>
                        entity.EntityModuleApprovalPaths?.Any(modulePath => modulePath.ApprovalPathId == path.Id) ?? false),
                    IsUserView = entity.CreatorId == userContext.UserId
                },
                HasApprovalPath = entity.EntityModuleApprovalPaths?
                    .Any(path => path.TargetEntityType == EntityType.Procurement) ?? false,
                ApprovalStatus = entity.ApprovalStatus,
                SubStatus = entity.LatestHistory?.LatestStatus?.SubStatus,
                CreatedOn = entity.CreatedOn,
                CreatorId = entity.CreatorId,
                ProjectCode = entity.Project.Code,
                CreatedBy = entity.CreatedBy,
                Project = new ProjectDto
                {
                    Id = entity.Project.Id,
                    Name = entity.Project.Name,
                    Code = entity.Project.Code,
                    TenantId = entity.Project.TenantId,
                    CompanyId = entity.Project.CompanyId,
                }
            };
        }

        public static decimal GetTaxPercentage(AdministrationDbContext context, IUserContext userContext)
        {
            var taxPercent = 0M;
            string taxPercentage = string.Empty;
            var coreSettingsCategories = context.CoreSettingCategories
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
                    .SingleOrDefault(settings => settings.UserId == userContext.UserId &&
                        settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            if (string.IsNullOrWhiteSpace(taxPercentage))
                taxPercentage = context.CompanySettings
                        .SingleOrDefault(settings => settings.CompanyId == userContext.CompanyId &&
                            settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            if (string.IsNullOrWhiteSpace(taxPercentage))
                taxPercentage = coreSetting.DefaultValue;

            decimal.TryParse(taxPercentage, out taxPercent);
            return taxPercent;
        }
    }

    public class ProcurementListCriteria : BaseFilterCriteria
    {
        public IEnumerable<Guid> ProjectIds { get; set; }

        public string ProjectName { get; set; }

        public string ProjectCode { get; set; }

        public string OrderNo { get; set; }

        public string Description { get; set; }

        public string SupplierName { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public bool IncludeDetails { get; set; }

        public IEnumerable<ProcurementStatus> ProcurementStatuses { get; set; }

        public DateOnlyRange Period { get; set; }
    }
}
