using Coengineer.Portal.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorAttachmentDeleteCommand : 
        IDbCommand2<VendorAttachmentDeleteModel> { }

    public class VendorAttachmentDeleteCommand(AdministrationDbContext dbContext) : 
        DbCommandBase2<VendorAttachmentDeleteModel>(dbContext, dbContext.UserContext),
        IVendorAttachmentDeleteCommand
    {
        private VendorAttachment _entityRef;

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_entityRef));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _entityRef = context.VendorAttachments
                .SingleOrDefault(attachment => attachment.Id == _cmd.VendorAttachmentId);

            return !Equals(_entityRef, null) &&
                !Equals(_cmd.VendorAttachmentId, Guid.Empty);
        }
    }

    public class VendorAttachmentDeleteModel
    {
        public Guid VendorAttachmentId { get; set; }
    }
}
