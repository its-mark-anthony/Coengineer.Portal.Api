using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ProcurementMapping
    {
        /* Procurement Line Item */
        public static ProcurementLineItemDto MapToProcurementLineItemDto(
            IEnumerable<ProjectBudgetDto> projectBudgets,
            ProcurementLineItem lineItem)
        {
            return new ProcurementLineItemDto()
            {
                Id = lineItem.Id,
                ProcurementId = lineItem.ProcurementId,
                ItemId = lineItem.ItemId,
                ItemType = lineItem.ItemType,
                Code = GetCode(projectBudgets, lineItem),
                Description = lineItem.Description,
                AccountAllocation = lineItem.AccountAllocation,
                Quantity = lineItem.Quantity,
                UnitPrice = lineItem.UnitPrice,
                Status = lineItem.Status
            };
        }

        private static string GetCode(IEnumerable<ProjectBudgetDto> projectBudgets, ProcurementLineItem lineItem)
        {
            var code = string.Empty;

            if (lineItem.ItemType == ProcurementItemType.ProjectBudget)
            {
                var budgets = projectBudgets?.Where(budget => budget.Id == lineItem.ItemId);
                if (!budgets.IsNullOrEmpty())
                    code = $"{budgets.FirstOrDefault().Code} - {budgets.FirstOrDefault().Name}";
            }

            return code;
        }

        /* Procurement Vendor */
        public static ProcurementVendorDto MapToProcurementVendorDto(ProcurementVendor vendor)
        {
            return vendor == null ? null : new ProcurementVendorDto
            {
                Id = vendor.Id,
                VendorId = vendor.VendorId,
                Name = vendor.Name,
                SupplierReference = vendor.SupplierReference,
                Address = new Address
                {
                    Street = vendor.AddressStreet,
                    City = vendor.AddressCity,
                    State = vendor.AddressState,
                    Country = vendor.AddressCountry,
                    PostalCode = vendor.AddressPostalCode,
                }
            };
        }

        public static ProcurementVendor MapProcurementVendorSaveDtoToVendor(ProcurementVendorSaveDto entity)
        {
            return entity == null ? null : new ProcurementVendor
            {
                Id = Guid.Empty,
                VendorId = entity.VendorId,
                Name = entity.Name,
                SupplierReference = entity.SupplierReference,
                AddressStreet = entity.Address?.Street,
                AddressCity = entity.Address?.City,
                AddressState = entity.Address?.State,
                AddressCountry = entity.Address?.Country,
                AddressPostalCode = entity.Address?.PostalCode
            };
        }

        /* Vendor Invoices */
        public static ProcurementVendorInvoiceDto MapToVendorInvoicesDto(ProcurementVendorInvoice vendorInvoice)
        {
            return vendorInvoice == null ? null : new ProcurementVendorInvoiceDto
            {
                Id = vendorInvoice.Id,
                FileName = vendorInvoice.FileName,
                SavedFileName = vendorInvoice.SavedFileName,
                ProcurementId = vendorInvoice.ProcurementId,
                FileUrl = vendorInvoice.FileUrl,
            };
        }

        /* Procurement Contact */
        public static ProcurementContactDto MapToProcurementContactDto(ProcurementContact contact)
        {
            return contact == null ? null : new ProcurementContactDto
            {
                Id = contact.Id,
                DeliveryId = contact.DeliveryId,
                Name = contact.Name,
                PhoneNumber = contact.PhoneNumber,
                Instruction = contact.Instruction,
                Address = new Address
                {
                    Street = contact.AddressStreet,
                    City = contact.AddressCity,
                    State = contact.AddressState,
                    Country = contact.AddressCountry,
                    PostalCode = contact.AddressPostalCode,
                }
            };
        }

        public static ProcurementContact MapProcurementContactSaveDtoToVendor(ProcurementContactSaveDto entity)
        {
            return entity == null ? null : new ProcurementContact
            {
                Id = Guid.Empty,
                DeliveryId = entity.DeliveryId,
                Name = entity.Name,
                PhoneNumber = entity.PhoneNumber,
                Instruction = entity.Instructions,
                AddressStreet = entity.Address?.Street,
                AddressCity = entity.Address?.City,
                AddressState = entity.Address?.State,
                AddressCountry = entity.Address?.Country,
                AddressPostalCode = entity.Address?.PostalCode
            };
        }

        /* Dockets */
        public static ProcurementDocketDto MapToDocketsDto(ProcurementDocket docket)
        {
            return docket == null ? null : new ProcurementDocketDto
            {
                Id = docket.Id,
                FileName = docket.FileName,
                SavedFileName = docket.SavedFileName,
                FileUrl = docket.FileUrl,
                ProcurementId = docket.ProcurementId,
            };
        }

        /* Invoices */
        public static ProcurementInvoiceDto MapToInvoicesDto(ProcurementInvoice vendorInvoice)
        {
            return vendorInvoice == null ? null : new ProcurementInvoiceDto
            {
                Id = vendorInvoice.Id,
                FileName = vendorInvoice.FileName,
                SavedFileName = vendorInvoice.SavedFileName,
                FileUrl = vendorInvoice.FileUrl,
                ProcurementId = vendorInvoice.ProcurementId,
            };
        }

    }
}
