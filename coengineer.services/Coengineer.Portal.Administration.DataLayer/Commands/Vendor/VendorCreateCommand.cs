using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorCreateCommand :
        IDbCommand2<VendorCreateCommandModel, Vendor>
    { }

    public class VendorCreateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<VendorCreateCommandModel, Vendor>(dbContext, dbContext.UserContext),
        IVendorCreateCommand
    {
        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new Vendor()
            {
                CompanyId = _cmd.CompanyId ?? UserContext.CompanyId,
                Name = _cmd.Name,
                TradingAs = _cmd.TradingAs,
                Abn = _cmd.Abn,
                Type = _cmd.Type,
                PaymentTerm = _cmd.PaymentTerm,
                CurrencyId = _cmd.CurrencyId,
                Phone = _cmd.Phone,
                Email = _cmd.Email,
                Comment = _cmd.Comment,
                IsActive = _cmd.IsActive,
                AddressStreet = _cmd.Address?.Street,
                AddressCity = _cmd.Address?.City,
                AddressState = _cmd.Address?.State,
                AddressCountry = _cmd.Address?.Country,
                AddressPostalCode = _cmd.Address?.PostalCode,
                Contacts = _cmd.VendorContacts?.Select(c => new VendorContact
                {
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                }).ToList()
            };

            await DbContext.AddAsync(createEntityRef);

            _result = createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            // Check when vendor to create is active
            if (_cmd.IsActive)
            {
                // Check existing active vendor with same name
                var vendorExists = context.Vendors.AsNoTracking()
                    .Any(v => v.IsActive && v.Name == _cmd.Name);
                if (vendorExists)
                {
                    _errorMessages.Add($"An active Vendor Name: {_cmd.Name}," +
                        $" already exist. Please set a different vendor name.");
                    return false;
                }
            }

            return true;
        }
    }

    public class VendorCreateCommandModel
    {
        public Guid? CompanyId { get; set; }

        public string Name { get; set; }

        public string TradingAs { get; set; }

        public string Abn { get; set; }

        public VendorType Type { get; set; }

        public PaymentTermType PaymentTerm { get; set; }

        public Guid? CurrencyId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Comment { get; set; }

        public bool IsActive { get; set; }

        public AddressSaveDto Address { get; set; }

        public IEnumerable<VendorContactCreateCommandModel> VendorContacts { get; set; }
    }
}
