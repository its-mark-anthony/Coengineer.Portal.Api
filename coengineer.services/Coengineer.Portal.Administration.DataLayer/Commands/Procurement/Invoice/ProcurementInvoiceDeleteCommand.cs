using Coengineer.Portal.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementInvoiceDeleteCommand : 
        IDbCommand2<ProcurementInvoiceDeleteModel> { }

    public class ProcurementInvoiceDeleteCommand : 
        DbCommandBase2<ProcurementInvoiceDeleteModel>,
        IProcurementInvoiceDeleteCommand
    {
        private ProcurementInvoice _procurementInvoice;

        public ProcurementInvoiceDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_procurementInvoice));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurementInvoice = context.ProcurementInvoices
                .SingleOrDefault(attachment => attachment.Id == _cmd.ProcurementInvoiceId);

            return !Equals(_procurementInvoice, null) &&
                !Equals(_cmd.ProcurementInvoiceId, Guid.Empty);
        }
    }

    public class ProcurementInvoiceDeleteModel
    {
        public Guid ProcurementInvoiceId { get; set; }
    }
}
