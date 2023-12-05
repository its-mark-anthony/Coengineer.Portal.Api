using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceLineItemCreateCommand :
        IDbCommand2<InvoiceLineItemCreateCommandModel, IdResponseDto>
    { }

    public class InvoiceLineItemCreateCommand :
        DbCommandBase2<InvoiceLineItemCreateCommandModel, IdResponseDto>,
        IInvoiceLineItemCreateCommand
    {
        private Invoice _invoice;
        private InvoiceLineItem _createEntityRef;

        public InvoiceLineItemCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new InvoiceLineItem()
            {
                InvoiceId = _cmd.InvoiceId,
                ItemId = _cmd.ItemId,
                ItemType = _cmd.ItemType,
                Label = _cmd.Label,
                Description = _cmd.Description,
                Quantity = _cmd.Quantity,
                UnitPrice = _cmd.UnitPrice,
                AccountAllocation = _cmd.AccountAllocation,
            };

            await DbContext.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;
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

    public class InvoiceLineItemCreateCommandModel
    {
        public string Item { get; set; }
        public Guid InvoiceId { get; set; }
        public Guid? ItemId { get; set; }
        public InvoiceItemType ItemType { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public AllocationType AccountAllocation { get; set; }
    }
}
