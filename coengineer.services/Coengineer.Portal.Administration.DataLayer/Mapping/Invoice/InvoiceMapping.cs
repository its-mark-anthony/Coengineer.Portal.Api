using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class InvoiceMapping
    {
        public static InvoiceDto MapToInvoiceDto(Invoice entity,
            Approver currentUserApprover,
            IEnumerable<ApprovalPath> usersApprovalPaths,
            decimal taxPercent)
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
                Status = entity.Status,
                InvoiceDate = entity.InvoiceDate,
                TaxPercent = taxPercent,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                LineItems = entity.LineItems?
                    .Select(lineItem => MapToInvoiceLineItemDto(lineItem))
                    .ToArray(),
                ApprovalStatus = entity.ApprovalStatus,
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
                        entity.EntityModuleApprovalPaths?.Any(modulePath => modulePath.ApprovalPathId == path.Id) ?? false)
                },
                HasApprovalPath = entity.EntityModuleApprovalPaths?
                    .Any(path => path.TargetEntityType == EntityType.Invoice) ?? false,
                CreatedOn = entity.CreatedOn,
                CreatorId = entity.CreatorId,
                ProjectCode = entity.Project.Code,
                CreatedBy = entity.CreatedBy,
                Vendor = VendorMapping.MapToVendorDto(entity.Vendor),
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
                Description = lineItem.Description,
                Quantity = lineItem.Quantity,
                UnitPrice = lineItem.UnitPrice,
                AccountAllocation = lineItem.AccountAllocation,
            };
        }
    }
}
