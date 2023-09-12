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
                .Include(procurement => procurement.EntityModuleApprovalPaths)
                .Include(procurement => procurement.Vendor)
                    .ThenInclude(vendor => vendor.Attachments)
                .ConditionalInclude(() => _criteria.IncludeDetails,
                    procurement => procurement.Delivery)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    procurement => procurement.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() =>
                    !string.IsNullOrWhiteSpace(_criteria.OrderNo) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description) ||
                    !string.IsNullOrWhiteSpace(_criteria.SupplierName),
                    procurement => procurement.OrderNo.Contains(_criteria.OrderNo) ||
                    procurement.Description.Contains(_criteria.Description) ||
                    (procurement.Vendor != null && procurement.Vendor.Name.Contains(_criteria.SupplierName)))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    procurement => procurement.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    procurement => procurement.EntityType.Equals(_criteria.EntityType.Value))
                .WherePropertyExists(_criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .ConditionalWhere(() =>
                    !_criteria.Statuses.IsNullOrEmpty(),
                    procurement => procurement.ApprovalHistories
                        .Where(history =>
                            history.BatchNumber == procurement.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => _criteria.Statuses.Contains(history.EntityStatus)));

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
            var summary = query
                .OrderBy(entity => entity.CreatedOn)
                .Select(entity => MapToProcurementDto(entity, taxPercentage,
                    currentUserApprover, currentUserApprovalPath, UserContext));

            return summary;
        }

        private static ProcurementDto MapToProcurementDto(
            Procurement entity,
            decimal taxPercentage,
            Approver currentUserApprover,
            IEnumerable<ApprovalPath> usersApprovalPaths,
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
                ApprovalStatus = entity.ApprovalStatus,
                TaxPercent = taxPercentage,
                LineItems = entity.LineItems?
                    .Select(lineItem => MapToProcurementLineItemDto(lineItem))
                    .ToArray(),
                Delivery = MapToDeliveryDto(entity.Delivery),
                Vendor = MapToVendorDto(entity.Vendor),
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
                CreatedOn = entity.CreatedOn,
                CreatorId = entity.CreatorId,
                ProjectCode = entity.Project.Code,
                CreatedBy = entity.CreatedBy
            };
        }

        private static ProcurementLineItemDto MapToProcurementLineItemDto(ProcurementLineItem lineItem)
        {
            return new ProcurementLineItemDto()
            {
                Id = lineItem.Id,
                ProcurementId = lineItem.ProcurementId,
                ItemId = lineItem.ItemId,
                ItemType = lineItem.ItemType,
                Description = lineItem.Description,
                AccountAllocation = lineItem.AccountAllocation,
                Quantity = lineItem.Quantity,
                UnitPrice = lineItem.UnitPrice,
                Status = lineItem.Status
            };
        }

        private static DeliveryDto MapToDeliveryDto(Delivery delivery)
        {
            return (delivery == null) ? null : new DeliveryDto
            {
                Id = delivery.Id,
                ContactUserName = delivery.ContactUserName,
                ContactUserId = delivery.ContactUserId,
                ContactPhone = delivery.ContactPhone,
                Instructions = delivery.Instructions,
                Address = new Address
                {
                    Street = delivery.AddressStreet,
                    City = delivery.AddressCity,
                    State = delivery.AddressState,
                    PostalCode = delivery.AddressPostalCode,
                    Country = delivery.AddressCountry,
                }
            };
        }

        private static VendorDto MapToVendorDto(Vendor vendor)
        {
            return (vendor == null) ? null : new VendorDto
            {
                Id = vendor.Id,
                Name = vendor.Name,
                SupplierReference = vendor.SupplierReference,
                Address = new Address
                {
                    Street = vendor.AddressStreet,
                    City = vendor.AddressCity,
                    State = vendor.AddressState,
                    PostalCode = vendor.AddressPostalCode,
                    Country = vendor.AddressCountry,
                }
            };
        }

        private decimal GetTaxPercentage()
        {
            var taxPercent = 0M;
            string taxPercentage = string.Empty;
            var context = (DbContext as AdministrationDbContext);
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

    public class ProcurementListCriteria : BaseFilterCriteria
    {
        public string OrderNo { get; set; }

        public string Description { get; set; }

        public string SupplierName { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public bool IncludeDetails { get; set; }
    }
}
