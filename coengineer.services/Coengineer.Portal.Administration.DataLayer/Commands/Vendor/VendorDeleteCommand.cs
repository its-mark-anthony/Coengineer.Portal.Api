using System;
using System.Linq;
using System.Threading.Tasks;

using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorDeleteCommand :
        IDbCommand2<VendorDeleteCommandModel>
    { }

    public class VendorDeleteCommand :
        DbCommandBase2<VendorDeleteCommandModel>,
        IVendorDeleteCommand
    {
        private Vendor _deleteEntityRef;

        public VendorDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_deleteEntityRef));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _deleteEntityRef = context.Vendors
                .SingleOrDefault(p => p.Id == _cmd.VendorId);
            if (Equals(_deleteEntityRef, null))
                throw new DatabaseAccessException(CommandStatus.ValidationFailed, "Vendor not found.");

            return !Equals(_deleteEntityRef, null) &&
                !Equals(_cmd.VendorId, Guid.Empty);
        }
    }

    public class VendorDeleteCommandModel
    {
        public Guid VendorId { get; set; }
    }
}
