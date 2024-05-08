using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceUpdateCommand : 
        IDbCommand2<InvoiceUpdateCommandModel, Invoice> { }

    public class InvoiceUpdateCommand : 
        DbCommandBase2<InvoiceUpdateCommandModel, Invoice>,
        IInvoiceUpdateCommand
    {
        private Invoice _invoice;
        private InvoiceVendor _invoiceVendor;

        public InvoiceUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _invoice.Title = _cmd.Title;
            _invoice.PaymentDate = _cmd.PaymentDate;
            _invoice.InvoiceDate = _cmd.InvoiceDate;
            _invoice.OrderReference = _cmd.OrderReference;
            _invoice.Retention = _cmd.Retention;
            _invoice.Forecast = _cmd.Forecast;

            _invoice.VendorId = _invoiceVendor?.Id;
            _invoice.Vendor = _invoiceVendor == null ?
                    InvoiceMapping.MapInvoiceVendorSaveDtoToVendor(_cmd.InvoiceVendorDetails) : null;

            // Remove not existing
            var removeLineItems = _invoice.LineItems
                .Where(item => !_cmd.LineItems.Any(saveItem => item.Id.Equals(saveItem.Id)));

            if (removeLineItems != null && removeLineItems.Any())
            {
                DbContext.RemoveRange(removeLineItems);
            }

            var counter = 0;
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
                    Label = saveItem.Label,
                    Description = saveItem.Description,
                    Quantity = saveItem.Quantity,
                    UnitPrice = saveItem.UnitPrice,
                    AccountAllocation = saveItem.AccountAllocation,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                });
            }

            await Task.Run(() => DbContext.UpdateRange(_invoice));
            _result = _invoice;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _invoice = context.Invoices
                .Include(entity => entity.Vendor)
                .Include(entity => entity.Attachments)
                .Include(invoice => invoice.LineItems)
                .SingleOrDefault(invoice => invoice.Id == _cmd.InvoiceId);

            // If same information exists apply same Invoice Vendor record
            _invoiceVendor = context.InvoiceVendors
                .Where(i => i.ClientId == _cmd.InvoiceVendorDetails.ClientId &&
                    i.Name == _cmd.InvoiceVendorDetails.Name &&
                    i.SupplierReference == _cmd.InvoiceVendorDetails.SupplierReference)
                .Where(i => i.AddressStreet == _cmd.InvoiceVendorDetails.Address.Street &&
                    i.AddressCity == _cmd.InvoiceVendorDetails.Address.City &&
                    i.AddressCountry == _cmd.InvoiceVendorDetails.Address.Country &&
                    i.AddressState == _cmd.InvoiceVendorDetails.Address.State &&
                    i.AddressPostalCode == _cmd.InvoiceVendorDetails.Address.PostalCode)
                .FirstOrDefault();

            return !Equals(_invoice, null) &&
                !Equals(_cmd.InvoiceId, Guid.Empty);
        }
    }

    public class InvoiceUpdateCommandModel
    {
        public Guid InvoiceId { get; set; }
        public string Title { get; set; }
        public string OrderReference { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public DateOnly? InvoiceDate { get; set; }
        public decimal? Retention { get; set; }
        public decimal? Forecast { get; set; }

        public InvoiceVendorSaveDto InvoiceVendorDetails { get; set; }
        public IEnumerable<InvoiceLineItemSaveModel> LineItems { get; set; }
    }

    public class InvoiceLineItemSaveModel
    {
        public Guid? Id { get; set; }

        public string Item { get; set; }
        public Guid? ItemId { get; set; }
        public InvoiceItemType ItemType { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public AllocationType AccountAllocation { get; set; }
    }
}
