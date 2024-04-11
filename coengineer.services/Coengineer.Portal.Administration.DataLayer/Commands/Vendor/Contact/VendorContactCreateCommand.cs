using System;
using System.Linq;
using System.Threading.Tasks;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorContactCreateCommand :
        IDbCommand2<VendorContactCreateCommandModel, IdResponseDto>
    { }

    public class VendorContactCreateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<VendorContactCreateCommandModel, IdResponseDto>(dbContext, dbContext.UserContext),
        IVendorContactCreateCommand
    {
        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new VendorContact
            {
                VendorId = _cmd.VendorId,
                Name = _cmd.Name,
                Phone = _cmd.Phone,
                Email = _cmd.Email,
            };

            await DbContext.AddAsync(createEntityRef);

            _result.Id = createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var vendor = context.Vendors
                .SingleOrDefault(p => p.Id == _cmd.VendorId);
            if (vendor == null)
            {
                _errorMessages.Add($"Vendor record is not found.");
                return false;
            }

            return !Equals(_cmd.VendorId, Guid.Empty);
        }
    }

    public class VendorContactCreateCommandModel
    {
        public Guid VendorId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
