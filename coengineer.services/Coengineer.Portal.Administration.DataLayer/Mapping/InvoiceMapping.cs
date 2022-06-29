using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class InvoiceMapping
    {
        public static InvoiceDto MapToInvoiceDto(Invoice entity)
        {
            return new InvoiceDto
            {
                Id = entity.Id,
                OrderReference = entity.OrderReference,
                InvoiceNo = entity.InvoiceNo,
                PaymentDate = entity.PaymentDate,
                InvoiceToId = entity.InvoiceToId,
                InvoiceTo = entity.Company?.Name,
                Company = CompanyMapping.MapToCompanyDto(entity.Company),
                Title = entity.Title,
                Status = entity.Status,
                InvoiceDate = entity.InvoiceDate,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                LineItems = entity.LineItems?
                    .Select(lineItem => MapToInvoiceLineItemDto(lineItem))
                    .ToArray(),
                ApprovalStatus = entity.ApprovalStatus,
                HasApprovalPath = entity.EntityModuleApprovalPaths?
                    .Any(path => path.Module.Code == EntityType.Invoice) ?? false
            };
        }

        public static InvoiceLineItemDto MapToInvoiceLineItemDto(InvoiceLineItem lineItem)
        {
            return new InvoiceLineItemDto
            {
                Id = lineItem.Id,
                InvoiceId = lineItem.InvoiceId,
                ItemId = lineItem.ItemId,
                ItemType = lineItem.ItemType,
                Item = lineItem.Item,
                Description = lineItem.Description,
                Quantity = lineItem.Quantity,
                UnitPrice = lineItem.UnitPrice,
                AccountAllocation = lineItem.AccountAllocation,
            };
        }
    }
}
