using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ProcurementMapping
    {
        /* Procurement Line Item */
        public static ProcurementLineItemDto MapToProcurementLineItemDto(ProcurementLineItem lineItem)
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
    }
}
