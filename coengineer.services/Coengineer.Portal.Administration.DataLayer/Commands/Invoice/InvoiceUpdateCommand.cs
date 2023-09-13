using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
            _invoice.PaymentDate = _cmd.PaymentDate;

            _invoice.VendorId = _cmd.Vendor.Id ?? null;
            _invoice.Vendor = !_cmd.Vendor.Id.HasValue ? VendorMapping.MapVendorSaveDtoToVendor(_cmd.Vendor) : null;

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

            if (_cmd.Vendor.Id.HasValue)
            {
                // Check Vendor Id
                var vendorExist = context.Vendors.AsNoTracking()
                    .Any(v => v.Id == _cmd.Vendor.Id);

                if (!vendorExist)
                {
                    _errorMessages.Add($"Assigned vendor Id {_cmd.Vendor.Id} does not exist.");
                    return false;
                }
            }

            return !Equals(_invoice, null) &&
                !Equals(_cmd.InvoiceId, Guid.Empty);
        }
    }

    public class InvoiceUpdateCommandModel
    {
        public Guid InvoiceId { get; set; }
        public string Title { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public VendorSaveDto Vendor { get; set; }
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
