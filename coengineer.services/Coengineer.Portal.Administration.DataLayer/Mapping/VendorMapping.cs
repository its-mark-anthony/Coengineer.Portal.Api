using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;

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
    }
}
