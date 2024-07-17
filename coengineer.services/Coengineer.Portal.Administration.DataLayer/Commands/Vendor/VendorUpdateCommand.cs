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
    public interface IVendorUpdateCommand :
        IDbCommand2<VendorUpdateCommandModel, Vendor>
    { }

    public class VendorUpdateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<VendorUpdateCommandModel, Vendor>(dbContext, dbContext.UserContext),
        IVendorUpdateCommand
    {
        private Vendor _updateEntityRef;

        protected override async Task BuildCommandAsync()
        {
            _updateEntityRef.CompanyId = _cmd.CompanyId ?? UserContext.CompanyId;
            _updateEntityRef.Name = _cmd.Name;
            _updateEntityRef.TradingAs = _cmd.TradingAs;
            _updateEntityRef.Abn = _cmd.Abn;
            _updateEntityRef.Type = _cmd.Type;
            _updateEntityRef.PaymentTerm = _cmd.PaymentTerm;
            _updateEntityRef.CurrencyId = _cmd.CurrencyId;
            _updateEntityRef.Phone = _cmd.Phone;
            _updateEntityRef.Email = _cmd.Email;
            _updateEntityRef.Comment = _cmd.Comment;
            _updateEntityRef.IsActive = _cmd.IsActive;
            _updateEntityRef.AddressStreet = _cmd.Address.Street;
            _updateEntityRef.AddressCity = _cmd.Address.City;
            _updateEntityRef.AddressState = _cmd.Address.State;
            _updateEntityRef.AddressPostalCode = _cmd.Address.PostalCode;
            _updateEntityRef.AddressCountry = _cmd.Address.Country;

            // Remove not contacts
            _cmd.VendorContacts ??= new List<VendorContactUpdateCommandModel>();
            var removeLineItems = _updateEntityRef.Contacts
                .Where(item => !_cmd.VendorContacts.Any(saveItem => item.Id.Equals(saveItem.Id)));
            if (removeLineItems != null && removeLineItems.Any())
                DbContext.RemoveRange(removeLineItems);

            foreach (var saveItem in _cmd.VendorContacts)
            {
                // Skip existing
                if (_updateEntityRef.Contacts.Any(item => item.Id == saveItem.Id))
                    continue;

                // Add new contacts
                _updateEntityRef.Contacts.Add(new VendorContact
                {
                    Name = saveItem.Name,
                    Email = saveItem.Email,
                    Phone = saveItem.Phone,
                });
            }

            await Task.Run(() => DbContext.UpdateRange(_updateEntityRef));

            _result = _updateEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _updateEntityRef = context.Vendors
                .Include(v => v.Contacts)
                .Include(v => v.Attachments)
                .SingleOrDefault(v => v.Id == _cmd.VendorId);
            if (_updateEntityRef == null)
            {
                _errorMessages.Add($"Vendor record is not found");
                return false;
            }

            // Check when vendor to create is set to active
            if (_cmd.IsActive)
            {
                // Check existing active vendor with same name
                var vendorExists = context.Vendors.AsNoTracking()
                    .Any(v => v.IsActive &&
                        v.Name == _cmd.Name &&
                        v.Id != _updateEntityRef.Id);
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

    public class VendorUpdateCommandModel
    {
        public Guid? CompanyId { get; set; }

        public Guid VendorId { get; set; }

        public string Name { get; set; }

        public string TradingAs { get; set; }

        public string Abn { get; set; }

        public VendorType? Type{ get; set; }

        public PaymentTermType PaymentTerm { get; set; }

        public Guid? CurrencyId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Comment { get; set; }

        public bool IsActive { get; set; }

        public AddressSaveDto Address { get; set; }

        public IEnumerable<VendorContactUpdateCommandModel> VendorContacts { get; set; }
    }
}
