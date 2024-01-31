using Coengineer.Portal.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementVendorInvoiceDeleteCommand : 
        IDbCommand2<ProcurementVendorInvoiceDeleteModel> { }

    public class ProcurementVendorInvoiceDeleteCommand : 
        DbCommandBase2<ProcurementVendorInvoiceDeleteModel>,
        IProcurementVendorInvoiceDeleteCommand
    {
        private ProcurementVendorInvoice _vendorInvoice;

        public ProcurementVendorInvoiceDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_vendorInvoice));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _vendorInvoice = context.ProcurementVendorInvoices
                .SingleOrDefault(attachment => attachment.Id == _cmd.VendorInvoiceId);

            return !Equals(_vendorInvoice, null) &&
                !Equals(_cmd.VendorInvoiceId, Guid.Empty);
        }
    }

    public class ProcurementVendorInvoiceDeleteModel
    {
        public Guid VendorInvoiceId { get; set; }
    }
}
