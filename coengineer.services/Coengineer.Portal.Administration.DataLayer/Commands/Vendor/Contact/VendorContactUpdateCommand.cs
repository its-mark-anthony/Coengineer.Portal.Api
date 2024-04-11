using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorContactUpdateCommand : 
        IDbCommand2<VendorContactUpdateCommandModel, IdResponseDto> { }

    public class VendorContactUpdateCommand(AdministrationDbContext dbContext) : 
        DbCommandBase2<VendorContactUpdateCommandModel, IdResponseDto>(dbContext, dbContext.UserContext),
        IVendorContactUpdateCommand
    {
        private VendorContact _updateEntityRef;

        protected override async Task BuildCommandAsync()
        {
            _updateEntityRef.Name = _cmd.Name;
            _updateEntityRef.Phone = _cmd.Phone;
            _updateEntityRef.Email = _cmd.Email;

            await Task.Run(() => DbContext.UpdateRange(_updateEntityRef));

            _result.Id = _updateEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _updateEntityRef = context.VendorContacts
                .SingleOrDefault(p => p.Id == _cmd.Id);
            if (_updateEntityRef == null)
            {
                _errorMessages.Add($"Vendor contact record is not found.");
                return false;
            }

            return !Equals(_updateEntityRef, null) &&
                !Equals(_cmd.Id, Guid.Empty);
        }
    }

    public class VendorContactUpdateCommandModel
    { 
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
