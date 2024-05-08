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
    public interface IInvoiceCreateCommand : 
        IDbCommand2<InvoiceCreateCommandModel, Invoice> { }

    public class InvoiceCreateCommand : 
        DbCommandBase2<InvoiceCreateCommandModel, Invoice>,
        IInvoiceCreateCommand
    {
        public InvoiceCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        private InvoiceVendor _invoiceVendor;

        protected override async Task BuildCommandAsync()
        {
            var _createEntityRef = new Invoice()
            {
                Title = _cmd.Title,
                InvoiceNo = _cmd.InvoiceNo, //GenerateOrderNo(),
                OrderReference = _cmd.OrderReference,
                InvoiceDate = _cmd.InvoiceDate,
                PaymentDate = _cmd.PaymentDate,
                Retention = _cmd.Retention,
                Forecast = _cmd.Forecast,
                EntityId = _cmd.EntityId,
                EntityType = _cmd.EntityType,
                VendorId = _invoiceVendor?.Id,
                Vendor = _invoiceVendor == null ? 
                    InvoiceMapping.MapInvoiceVendorSaveDtoToVendor(_cmd.InvoiceVendorDetails) : null,
                LineItems = CreateLineItems(),
                StatusHistories = new List<InvoiceStatusHistory>() {
                    new() { Status = InvoiceStatus.Draft }},
                IsDeleted = false,
            };

            await DbContext.AddAsync(_createEntityRef);

            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var invoiceNoExists = context.Invoices.AsNoTracking()
                .Where(i => i.EntityId == _cmd.EntityId)
                .Any(i => i.InvoiceNo == _cmd.InvoiceNo);
            if (invoiceNoExists)
            {
                _errorMessages.Add($"Invoice No: {_cmd.InvoiceNo}, already exist. Please set a different name.");
                return false;
            }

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

            if (_cmd.EntityType == EntityType.Project)
            {
                // Check Approval Path of Project
                var _project = context.Projects
                        .AsNoTracking()
                        .Include(project => project.EntityModuleApprovalPaths)
                        .Where(project => project.Id == _cmd.EntityId);

                if (!_project.Any())
                {
                    _errorMessages.Add($"Error assigned entity {_cmd.EntityId} is not found.");
                    return false;
                }

                if (!_project.Any(project => project.EntityModuleApprovalPaths
                  .Any(path => path.TargetEntityType == EntityType.Invoice)))
                {
                    _errorMessages.Add($"Error no invoice approval path assigned on {Enum.GetName(_cmd.EntityType)}.");
                    return false;
                }
            }

            return !_cmd.EntityId.Equals(Guid.Empty);
        }

        private ICollection<InvoiceLineItem> CreateLineItems()
        {
            if (_cmd.LineItems.IsNullOrEmpty()) { return null; }
            var counter = 0;
            return _cmd.LineItems
                .Select(item => new InvoiceLineItem()
                {
                    InvoiceId = Guid.Empty,
                    ItemId = item.ItemId,
                    ItemType = item.ItemType,
                    Label = item.Label,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    AccountAllocation = item.AccountAllocation,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                }).ToArray();
        }
    }

    public class InvoiceCreateCommandModel
    {
        public string InvoiceNo { get; set; }
        public string Title { get; set; }
        public string OrderReference { get; set; }
        public decimal? Retention { get; set; }
        public decimal? Forecast { get; set; }
        public DateOnly? InvoiceDate { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public InvoiceVendorSaveDto InvoiceVendorDetails { get; set; }
        public IEnumerable<InvoiceLineItemCreateCommandModel> LineItems { get; set; }
    }
}
