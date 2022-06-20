using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceLineItemDeleteCommand : 
        IDbCommand2<InvoiceLineItemDeleteCommandModel> { }

    public class InvoiceLineItemDeleteCommand : 
        DbCommandBase2<InvoiceLineItemDeleteCommandModel>,
        IInvoiceLineItemDeleteCommand
    {
        private InvoiceLineItem _invoiceLineItem;

        public InvoiceLineItemDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_invoiceLineItem));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _invoiceLineItem = context.InvoiceLineItems
                .SingleOrDefault(invoice => invoice.Id == _cmd.InvoiceLineItemId);

            return !Equals(_invoiceLineItem, null) &&
                !Equals(_cmd.InvoiceLineItemId, Guid.Empty);
        }
    }

    public class InvoiceLineItemDeleteCommandModel
    { 
        public Guid InvoiceLineItemId { get; set; }
    }
}
