using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceDeleteCommand : 
        IDbCommand2<InvoiceDeleteCommandModel, IdResponseDto> { }

    public class InvoiceDeleteCommand(AdministrationDbContext dbContext) : 
        DbCommandBase2<InvoiceDeleteCommandModel, IdResponseDto>(dbContext, dbContext.UserContext),
        IInvoiceDeleteCommand
    {
        private Invoice _invoice;

        protected override async Task BuildCommandAsync()
        {
            _invoice.IsDeleted = true;

            await Task.Run(() => DbContext.Update(_invoice));

            _result.Id = _invoice.Id;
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
