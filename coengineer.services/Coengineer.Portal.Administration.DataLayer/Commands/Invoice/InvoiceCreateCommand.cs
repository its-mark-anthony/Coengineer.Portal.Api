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
    public interface IInvoiceCreateCommand : 
        IDbCommand2<InvoiceCreateCommandModel, IdResponseDto> { }

    public class InvoiceCreateCommand : 
        DbCommandBase2<InvoiceCreateCommandModel, IdResponseDto>,
        IInvoiceCreateCommand
    {
        public InvoiceCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var _createEntityRef = new Invoice()
            {
                Title = _cmd.Title,
                InvoiceNo = _cmd.InvoiceNo, //GenerateOrderNo(),
                OrderReference = _cmd.OrderReference,
                InvoiceDate = _cmd.InvoiceDate,
                PaymentDate = _cmd.PaymentDate ?? _cmd.InvoiceDate?.AddDays(30),
                EntityId = _cmd.EntityId,
                EntityType = _cmd.EntityType,
                Status = InvoiceStatus.Draft,
                VendorId = _cmd.Vendor.Id.HasValue ?_cmd.Vendor.Id.Value : null,
                Vendor = !_cmd.Vendor.Id.HasValue ? VendorMapping.MapVendorSaveDtoToVendor(_cmd.Vendor) : null,
                LineItems = CreateLineItems()
            };

            await DbContext.AddAsync(_createEntityRef);

            _result.Id = _createEntityRef.Id;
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

            return _cmd.LineItems
                .Select(item => new InvoiceLineItem()
                {
                    InvoiceId = Guid.Empty,
                    ItemId = item.ItemId,
                    ItemType = item.ItemType,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    AccountAllocation = item.AccountAllocation,
                }).ToArray();
        }
    }

    public class InvoiceCreateCommandModel
    {
        public string InvoiceNo { get; set; }
        public string Title { get; set; }
        public string OrderReference { get; set; }
        public DateOnly? InvoiceDate { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public VendorSaveDto Vendor { get; set; }
        public IEnumerable<InvoiceLineItemCreateCommandModel> LineItems { get; set; }
    }
}
