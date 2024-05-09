using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class InvoiceMapping
    {
        public static InvoiceDto MapToInvoiceDto(Invoice entity,
            Approver currentUserApprover,
            IEnumerable<ApprovalPath> usersApprovalPaths,
            decimal taxPercent,
            IUserContext userContext)
        {
            return new InvoiceDto
            {
                Id = entity.Id,
                OrderReference = entity.OrderReference,
                InvoiceNo = entity.InvoiceNo,
                PaymentDate = entity.PaymentDate,
                InvoiceTo = entity.InvoiceTo,
                InvoiceToContactId = entity.InvoiceToContactId,
                Contact = ContactMapping.MapToContactDto(entity.Contact),
                Title = entity.Title,
                InvoiceDate = entity.InvoiceDate,
                Retention = entity.Retention,
                TaxPercent = taxPercent,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                Forecast = entity.Forecast ?? entity.LineItems?.Sum(item => item.Quantity * item.UnitPrice),
                Status = entity.StatusHistories.Any() ? entity.StatusHistories
                        .OrderByDescending(history => history.CreatedOn).Take(1)
                        .FirstOrDefault().Status : null,
                LineItems = entity.LineItems?
                    .OrderBy(lineItem => lineItem.CreatedOn)
                    .Select(lineItem => MapToInvoiceLineItemDto(lineItem))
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
                ApprovalStatus = entity.ApprovalStatus,
                SubStatus = entity.LatestHistory?.LatestStatus?.SubStatus,
                ApproverSubStatuses = entity.EntityModuleApprovalPaths
                    .Where(projectPath => projectPath.TargetEntityType == EntityType.Invoice)
                    .SelectMany(projectPath => projectPath.ApprovalPath.ApprovalPathItems)
                    .Where(pathItem => pathItem.ApproverId == entity.LatestHistory?.NextApproverId)
                    .SelectMany(pathItem => pathItem.ApprovalPathItemStatuses)
                    .Select(pathItem => pathItem.SubStatus).Any() ?
                entity.EntityModuleApprovalPaths
                    .Where(projectPath => projectPath.TargetEntityType == EntityType.Invoice)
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
                    .Any(path => path.TargetEntityType == EntityType.Invoice) ?? false,
                CreatedOn = entity.CreatedOn,
                CreatorId = entity.CreatorId,
                ProjectCode = entity.Project.Code,
                CreatedBy = entity.CreatedBy,
                Vendor = MapToInvoiceVendorDto(entity.Vendor, entity.Attachments),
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

        public static InvoiceLineItemDto MapToInvoiceLineItemDto(
            InvoiceLineItem lineItem)
        {
            return new InvoiceLineItemDto
            {
                Id = lineItem.Id,
                InvoiceId = lineItem.InvoiceId,
                OtherItem = lineItem.OtherItem,
                Item = ProjectBudgetMapping.MapToProjectBudgetDto(lineItem.Item),
                ItemId = lineItem.ItemId,
                ItemType = lineItem.ItemType,
                Label = lineItem.Label,
                Description = lineItem.Description,
                Quantity = lineItem.Quantity,
                UnitPrice = lineItem.UnitPrice,
                AccountAllocation = lineItem.AccountAllocation,
            };
        }

        /* Invoice Vendor */
        public static InvoiceVendorDto MapToInvoiceVendorDto(InvoiceVendor vendor, ICollection<Attachment> attachments)
        {
            return vendor == null ? null : new InvoiceVendorDto
            {
                Id = vendor.Id,
                ClientId = vendor.ClientId,
                Name = vendor.Name,
                SupplierReference = vendor.SupplierReference,
                Address = new Address
                {
                    Street = vendor.AddressStreet,
                    City = vendor.AddressCity,
                    State = vendor.AddressState,
                    Country = vendor.AddressCountry,
                    PostalCode = vendor.AddressPostalCode,
                },
            };
        }

        public static InvoiceVendor MapInvoiceVendorSaveDtoToVendor(InvoiceVendorSaveDto entity)
        {
            return entity == null ? null : new InvoiceVendor
            {
                Id = Guid.Empty,
                ClientId = entity.ClientId,
                Name = entity.Name,
                SupplierReference = entity.SupplierReference,
                AddressStreet = entity.Address?.Street,
                AddressCity = entity.Address?.City,
                AddressState = entity.Address?.State,
                AddressCountry = entity.Address?.Country,
                AddressPostalCode = entity.Address?.PostalCode
            };
        }
    }
}
