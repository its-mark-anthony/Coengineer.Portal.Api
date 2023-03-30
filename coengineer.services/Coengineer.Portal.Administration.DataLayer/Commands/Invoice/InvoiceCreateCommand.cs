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
                InvoiceTo = _cmd.InvoiceTo,
                InvoiceToContactId = _cmd.InvoiceToContactId,
                OrderReference = _cmd.OrderReference,
                InvoiceDate = _cmd.InvoiceDate,
                PaymentDate = _cmd.PaymentDate ?? _cmd.InvoiceDate?.Plus(Duration.FromDays(30)),
                EntityId = _cmd.EntityId,
                EntityType = _cmd.EntityType,
                Status = InvoiceStatus.Draft,
                LineItems = CreateLineItems()
            };

            // Create/Update InvoiceTo based on selected ContactId
            var context = (DbContext as AdministrationDbContext);
            if (!Equals(_createEntityRef.InvoiceToContactId, null))
            {
                var contact = context.Contacts
                    .AsNoTracking()
                    .SingleOrDefault(contact => contact.Id == _cmd.InvoiceToContactId);
                if (contact != null)
                    _createEntityRef.InvoiceTo = contact.Name;
            }
            else if(!string.IsNullOrEmpty(_createEntityRef.InvoiceTo))
            {
                var contact = context.Contacts
                    .AsNoTracking()
                    .SingleOrDefault(contact => contact.Name == _cmd.InvoiceTo &&
                                     contact.Type == ContactOrigin.Invoice);
                if (contact != null)
                    _createEntityRef.InvoiceToContactId = contact.Id;
                else
                    _createEntityRef.Contact = new Contact
                    {
                        Name = _cmd.InvoiceTo,
                        Type = ContactOrigin.Invoice,
                        CompanyId = UserContext.CompanyId
                    };
            }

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
                    Item = item.Item,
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
        public string InvoiceTo { get; set; }
        public Guid? InvoiceToContactId { get; set; }
        public string OrderReference { get; set; }
        public Instant? InvoiceDate { get; set; }
        public Instant? PaymentDate { get; set; }
        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public IEnumerable<InvoiceLineItemCreateCommandModel> LineItems { get; set; }
    }
}
