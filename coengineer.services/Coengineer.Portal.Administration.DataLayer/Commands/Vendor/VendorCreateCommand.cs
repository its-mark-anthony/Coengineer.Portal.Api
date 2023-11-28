using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorCreateCommand :
        IDbCommand2<VendorCreateCommandModel, Vendor>
    { }

    public class VendorCreateCommand :
        DbCommandBase2<VendorCreateCommandModel, Vendor>,
        IVendorCreateCommand
    {
        public VendorCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new Vendor()
            {
                Name = _cmd.Name,
                SupplierReference = _cmd.SupplierReference,
                AddressStreet = _cmd.Address?.Street,
                AddressCity = _cmd.Address?.City,
                AddressState = _cmd.Address?.State,
                AddressCountry = _cmd.Address?.Country,
                AddressPostalCode = _cmd.Address?.PostalCode
            };

            await DbContext.AddAsync(createEntityRef);
            _result = createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var clientExists = context.Vendors.AsNoTracking()
                .Any(v => v.Name == _cmd.Name && v.SupplierReference == _cmd.SupplierReference);
            if (clientExists)
            {
                _errorMessages.Add($"Vendor Name: {_cmd.Name} and Supplier Reference: {_cmd.SupplierReference}," +
                    $" already exist. Please set a different name or supplier.");
                return false;
            }

            return true;
        }
    }

    public class VendorCreateCommandModel
    {
        public string Name { get; set; }
        public string SupplierReference { get; set; }
        public AddressSaveDto Address { get; set; }
    }
}
