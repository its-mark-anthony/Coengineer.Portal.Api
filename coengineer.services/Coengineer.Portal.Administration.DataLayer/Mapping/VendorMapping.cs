using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class VendorMapping
    {
        public static VendorDto MapToVendorDto(Vendor vendor)
        {
            return vendor == null ? null : new VendorDto
            {
                Id = vendor.Id,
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
                Attachments = vendor.Attachments?.Select(attachment => new AttachmentDto 
                { 
                    Id = attachment.Id,
                    FileName = attachment.FileName,
                    EntityId = attachment.EntityId,
                    EntityType = attachment.EntityType,
                    FileUrl = attachment.FileUrl,
                    SavedFileName = attachment.SavedFileName,
                }).ToArray()
            };
        }

        public static Vendor MapVendorSaveDtoToVendor(VendorSaveDto entity)
        {
            return entity == null ? null : new Vendor
            {
                Id = entity.Id ?? Guid.Empty,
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
