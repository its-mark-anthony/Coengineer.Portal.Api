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
        private Invoice _createEntityRef;
        private ICollection<Invoice> _invoices;

        public InvoiceCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Invoice()
            {
                Title = _cmd.Title,
                InvoiceNo = GenerateOrderNo(),
                InvoiceToId = _cmd.InvoiceToId,
                OrderReference = _cmd.OrderReference,
                InvoiceDate = _cmd.InvoiceDate,
                PaymentDate = _cmd.InvoiceDate.Plus(Duration.FromDays(30)),
                EntityId = _cmd.EntityId,
                EntityType = _cmd.EntityType,
                Status  = InvoiceStatus.Draft,
                LineItems = CreateLineItems()
            };

            await DbContext.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _invoices = context.Invoices
                .Where(p => p.EntityId == _cmd.EntityId)
                .ToList();

            if (_cmd.EntityType == EntityType.Project)
            {
                // Check Approval Path of Project
                var _project = context.Projects
                        .Include(project => project.EntityModuleApprovalPaths)
                            .ThenInclude(path => path.Module)
                        .Where(project => project.Id == _cmd.EntityId)
                        .AsEnumerable();

                if (_project.IsNullOrEmpty())
                {
                    _errorMessages.Add($"Error assigned entity {_cmd.EntityId} is not found.");
                    return false;
                }

                if (!_project.Any(project => project.EntityModuleApprovalPaths
                  .Any(path => path.Module.Code == EntityType.Invoice)))
                {
                    var name = EntityType.GetName(_cmd.EntityType);
                    _errorMessages.Add($"Error no invoice approval path assigned on {name}.");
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
                    Item = item.Item,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    AccountAllocation = item.AccountAllocation,
                }).ToArray();
        }

        private string GenerateOrderNo()
        {
            var context = (DbContext as AdministrationDbContext);
            var maximumCodeGenerated = (!_invoices.IsNullOrEmpty()) ? _invoices
                .Select(invoice =>
                {
                    var splittedCode = invoice.InvoiceNo?.Split("-");
                    return splittedCode?.Length > 1 ?
                        int.Parse(splittedCode.Last()) :
                        _invoices.Count;
                }).Max() : 0;
            var nextTargetNo = maximumCodeGenerated + 1;
            var sequenceCode = nextTargetNo.ToString("D3");

            return CommonUtility.FormatOrderNo(GlobalConstants.InvoicePrefix, sequenceCode);
        }
    }

    public class InvoiceCreateCommandModel
    {
        public string Title { get; set; }
        public Guid? InvoiceToId { get; set; }
        public string OrderReference { get; set; }
        public Instant InvoiceDate { get; set; }
        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public IEnumerable<InvoiceLineItemCreateCommandModel> LineItems { get; set; }
    }
}
