using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceUpdateCommand : 
        IDbCommand2<InvoiceUpdateCommandModel, IdResponseDto> { }

    public class InvoiceUpdateCommand : 
        DbCommandBase2<InvoiceUpdateCommandModel, IdResponseDto>,
        IInvoiceUpdateCommand
    {
        private Invoice _invoice;

        public InvoiceUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _invoice.Title = _cmd.Title;
            _invoice.InvoiceTo = _cmd.InvoiceTo;
            _invoice.PaymentDate = _cmd.PaymentDate;

            await Task.Run(() => DbContext.UpdateRange(_invoice));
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

    public class InvoiceUpdateCommandModel
    { 
        public Guid InvoiceId { get; set; }
        public string Title { get; set; }
        public string InvoiceTo { get; set; }
        public Instant? PaymentDate { get; set; }
    }
}
