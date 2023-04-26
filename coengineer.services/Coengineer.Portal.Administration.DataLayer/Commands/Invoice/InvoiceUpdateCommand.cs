using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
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
            _invoice.InvoiceToContactId = _cmd.InvoiceToContactId;

            // Create/Update InvoiceTo based on selected ContactId
             var context = (DbContext as AdministrationDbContext);
            if (!Equals(_invoice.InvoiceToContactId, null))
            {
                var contact = context.Contacts
                    .AsNoTracking()
                    .SingleOrDefault(contact => contact.Id == _cmd.InvoiceToContactId);
                if (contact != null)
                    _invoice.InvoiceTo = contact.Name;
            }
            else if(!string.IsNullOrEmpty(_invoice.InvoiceTo))
            {
                var contact = context.Contacts
                    .AsNoTracking()
                    .SingleOrDefault(contact => contact.Name == _cmd.InvoiceTo &&
                                     contact.Type == ContactOrigin.Invoice);
                if (contact != null)
                    _invoice.InvoiceToContactId = contact.Id;
                else
                    _invoice.Contact = new Contact
                    {
                        Name = _cmd.InvoiceTo,
                        Type = ContactOrigin.Invoice,
                        CompanyId = UserContext.CompanyId
                    };
            }

            // Remove not existing
            var removeLineItems = _invoice.LineItems
                .Where(item => !_cmd.LineItems.Any(saveItem => item.Id.Equals(saveItem.Id)));

            if (removeLineItems != null && removeLineItems.Any())
            {
                DbContext.RemoveRange(removeLineItems);
            }

            foreach (var saveItem in _cmd.LineItems)
            {
                // Skip existing
                if (_invoice.LineItems.Any(item => item.Id == saveItem.Id))
                {
                    continue;
                }

                // Add new items
                _invoice.LineItems.Add(new InvoiceLineItem
                {
                    InvoiceId = _invoice.Id,
                    ItemId = saveItem.ItemId,
                    ItemType = saveItem.ItemType,
                    Item = saveItem.Item,
                    Description = saveItem.Description,
                    Quantity = saveItem.Quantity,
                    UnitPrice = saveItem.UnitPrice,
                    AccountAllocation = saveItem.AccountAllocation,
                });
            }


            await Task.Run(() => DbContext.UpdateRange(_invoice));
            _result.Id = _invoice.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _invoice = context.Invoices
                .Include(invoice => invoice.LineItems)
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
        public Guid? InvoiceToContactId { get; set; }
        public Instant? PaymentDate { get; set; }

        public IEnumerable<InvoiceLineItemSaveModel> LineItems { get; set; }
    }

    public class InvoiceLineItemSaveModel
    {
        public Guid? Id { get; set; }

        public string Item { get; set; }
        public Guid? ItemId { get; set; }
        public InvoiceItemType ItemType { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public AllocationType AccountAllocation { get; set; }
    }
}
