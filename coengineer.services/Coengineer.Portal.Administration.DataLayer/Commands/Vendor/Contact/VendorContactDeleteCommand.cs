using System;
using System.Linq;
using System.Threading.Tasks;

using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorContactDeleteCommand : 
        IDbCommand2<VendorContactDeleteCommandModel> { }

    public class VendorContactDeleteCommand : 
        DbCommandBase2<VendorContactDeleteCommandModel>,
        IVendorContactDeleteCommand
    {
        private VendorContact _deleteEntityRef;

        public VendorContactDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_deleteEntityRef));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _deleteEntityRef = context.VendorContacts
                .SingleOrDefault(p => p.Id == _cmd.VendorContactId);
            if (Equals(_deleteEntityRef, null))
                throw new DatabaseAccessException(CommandStatus.ValidationFailed, "Vendor contact not found.");

            return !Equals(_deleteEntityRef, null) &&
                !Equals(_cmd.VendorContactId, Guid.Empty);
        }
    }

    public class VendorContactDeleteCommandModel
    { 
        public Guid VendorContactId { get; set; }
    }
}
