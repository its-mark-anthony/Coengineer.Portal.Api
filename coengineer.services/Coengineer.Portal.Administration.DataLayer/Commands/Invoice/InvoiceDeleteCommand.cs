using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceDeleteCommand : 
        IDbCommand2<InvoiceDeleteCommandModel> { }

    public class InvoiceDeleteCommand : 
        DbCommandBase2<InvoiceDeleteCommandModel>,
        IInvoiceDeleteCommand
    {
        private Invoice _invoice;

        public InvoiceDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_invoice));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _invoice = context.Invoices
                .SingleOrDefault(invoice => invoice.Id == _cmd.InvoiceId);

            return !Equals(_invoice, null) &&
                !Equals(_cmd.InvoiceId, Guid.Empty);
        }
    }

    public class InvoiceDeleteCommandModel
    { 
        public Guid InvoiceId { get; set; }
    }
}
