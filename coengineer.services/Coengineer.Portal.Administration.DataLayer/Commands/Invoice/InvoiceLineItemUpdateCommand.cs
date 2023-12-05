using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceLineItemUpdateCommand :
        IDbCommand2<InvoiceLineItemUpdateCommandModel, IdResponseDto>
    { }

    public class InvoiceLineItemUpdateCommand :
        DbCommandBase2<InvoiceLineItemUpdateCommandModel, IdResponseDto>,
        IInvoiceLineItemUpdateCommand
    {
        private InvoiceLineItem _invoiceLineItem;

        public InvoiceLineItemUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _invoiceLineItem.ItemId = _cmd.ItemId;
            _invoiceLineItem.ItemType = _cmd.ItemType;
            _invoiceLineItem.Label = _cmd.Label;
            _invoiceLineItem.Description = _cmd.Description;
            _invoiceLineItem.Quantity = _cmd.Quantity;
            _invoiceLineItem.UnitPrice = _cmd.UnitPrice;
            _invoiceLineItem.AccountAllocation = _cmd.AccountAllocation;

            await Task.Run(() => DbContext.UpdateRange(_invoiceLineItem));
            _result.Id = _invoiceLineItem.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _invoiceLineItem = context.InvoiceLineItems
                .SingleOrDefault(lineItem => lineItem.Id == _cmd.InvoiceLineItemId &&
                                             lineItem.InvoiceId == _cmd.InvoiceId);

            return !Equals(_invoiceLineItem, null) &&
                !Equals(_cmd.InvoiceLineItemId, Guid.Empty);
        }
    }

    public class InvoiceLineItemUpdateCommandModel
    {
        public Guid InvoiceId { get; set; }
        public Guid InvoiceLineItemId { get; set; }
        public Guid ItemId { get; set; }
        public InvoiceItemType ItemType { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public string Item { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public AllocationType AccountAllocation { get; set; }
    }
}
