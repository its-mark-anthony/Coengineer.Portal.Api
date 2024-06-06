using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

using Microsoft.EntityFrameworkCore;

using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceSplitCreateCommand : 
        IDbCommand2<InvoiceSplitCreateCommandModel, Invoice> { }

    public class InvoiceSplitCreateCommand(
        AdministrationDbContext dbContext,
        IInvoiceCreateCommand invoiceCreateCommand) : 
        DbCommandBase2<InvoiceSplitCreateCommandModel, Invoice>(dbContext, dbContext.UserContext),
        IInvoiceSplitCreateCommand
    {
        private readonly IInvoiceCreateCommand invoiceCreateCommand = invoiceCreateCommand;

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);
            var originalEntityRef = context.Invoices.AsNoTracking()
                .Include(i => i.Vendor)
                .Include(i => i.LineItems)
                .FirstOrDefault(i => i.Id.Equals(_cmd.InvoiceId));

            // Update the line items to new quantity
            var newLineItems = new List<InvoiceLineItemCreateCommandModel>();
            foreach (var item in originalEntityRef.LineItems)
            {
                var newItemQuantity = _cmd.Items.FirstOrDefault(i => i.ItemId.Equals(item.Id));

                // Copy Item and update quantity
                var copyItem = new InvoiceLineItemCreateCommandModel();
                copyItem.ItemId = item.ItemId;
                copyItem.ItemType = item.ItemType;
                copyItem.Label = item.Label;
                copyItem.Description = item.Description;
                copyItem.UnitPrice = item.UnitPrice;
                copyItem.AccountAllocation = item.AccountAllocation;
                copyItem.Quantity = newItemQuantity.Quantity;
                newLineItems.Add(copyItem);

                // Reflect changes to the original invoice
                item.Quantity -= newItemQuantity.Quantity;
            }

            // Create the new invoice then update the original invoice
            await invoiceCreateCommand.ExecuteAsync(new InvoiceCreateCommandModel
            {
                InvoiceNo = _cmd.InvoiceNo,
                Title = originalEntityRef.Title,
                OrderReference = originalEntityRef.OrderReference,
                Retention = originalEntityRef.Retention,
                Forecast = originalEntityRef.Forecast,
                InvoiceDate = originalEntityRef.InvoiceDate,
                PaymentDate = originalEntityRef.PaymentDate,
                EntityId = originalEntityRef.EntityId,
                EntityType = originalEntityRef.EntityType,
                InvoiceVendorDetails = new Models.InvoiceVendorSaveDto
                {
                    Id = originalEntityRef.Vendor.Id,
                    Name = originalEntityRef.Vendor.Name,
                    ClientId = originalEntityRef.Vendor.ClientId.Value,
                    Address = new Models.AddressSaveDto
                    {
                        Street = originalEntityRef.Vendor.AddressStreet,
                        City = originalEntityRef.Vendor.AddressCity,
                        PostalCode = originalEntityRef.Vendor.AddressPostalCode,
                        Country = originalEntityRef.Vendor.AddressCountry,
                        State = originalEntityRef.Vendor.AddressState
                    },
                    SupplierReference = originalEntityRef.Vendor.SupplierReference,
                },
                LineItems = newLineItems,
            });

            await Task.Run(() =>
            {
                context.UpdateRange(originalEntityRef);

                var zeroQuantityLineItem = originalEntityRef.LineItems.Where(i => i.Quantity == 0);
                if (zeroQuantityLineItem.Any())
                    context.RemoveRange(zeroQuantityLineItem);
            });
            
            _result = invoiceCreateCommand.GetResult();
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var existingReference = context.Invoices.AsNoTracking()
                .Include(i => i.ApprovalHistories)
                .FirstOrDefault(i => i.Id.Equals(_cmd.InvoiceId));

            if (existingReference == null)
            {
                _errorMessages.Add("Invoice not found");
                return false;
            }

            if (existingReference.ApprovalStatus != ApprovalStatus.Drafted)
            {
                _errorMessages.Add("Invoice is not in draft status");
                return false;
            }

            return true;
        }
    }

    public class InvoiceSplitCreateCommandModel
    {
        public Guid InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public IEnumerable<InvoiceSplitItemCreateCommandModel> Items { get; set; }
    }

    public class InvoiceSplitItemCreateCommandModel
    {
        public Guid ItemId { get; set; }
        public int Quantity { get; set; }
    }
}
