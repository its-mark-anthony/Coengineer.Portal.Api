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
    public interface IProcurementCreateCommand :
        IDbCommand2<ProcurementCreateCommandModel, Procurement>
    { }

    public class ProcurementCreateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<ProcurementCreateCommandModel, Procurement>(dbContext, dbContext.UserContext),
        IProcurementCreateCommand
    {
        private ICollection<Procurement> _procurements;
        private Procurement _createEntityRef;
        private ProcurementVendor _procurementVendor;
        private ProcurementContact _procurementContact;

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);

            _createEntityRef = new Procurement()
            {
                OrderNo = _cmd.OrderNo,// GenerateOrderNo(),
                IsApplyGst = _cmd.IsApplyGst,
                OrderDate = _cmd.OrderDate,
                DeliveryDate = _cmd.DeliveryDate,
                Description = _cmd.Description,
                EntityId = _cmd.EntityId,
                EntityType = _cmd.EntityType,
                VendorId = _procurementVendor == null ? Guid.Empty : _procurementVendor.Id,
                Vendor = _procurementVendor == null ?
                    ProcurementMapping.MapProcurementVendorSaveDtoToVendor(_cmd.ProcurementVendorDetails) : null,
                ContactId = _procurementContact == null ? Guid.Empty : _procurementContact.Id,
                Contact = _procurementContact == null ?
                    ProcurementMapping.MapProcurementContactSaveDtoToVendor(_cmd.ProcurementContactDetails) : null,
                LineItems = CreateLineItems(),
                Requestors = !_cmd.RequestorUserIds.IsNullOrEmpty() ? 
                    _cmd.RequestorUserIds.Select(userId => new ProcurementRequestor ()
                    {
                        UserId = userId,
                    }).ToList() : null,
                CurrencyId = _cmd.CurrencyId,
                UnitOfMeasurement = _cmd.UnitOfMeasurement,
                StatusHistories = new List<ProcurementStatusHistory>() {
                    new() { Status = ProcurementStatus.DraftInProgress }},
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var orderNoExists = context.Procurements
                .AsNoTracking()
                .Where(p => p.EntityId == _cmd.EntityId)
                .Any(p => p.OrderNo == _cmd.OrderNo);
            if (orderNoExists)
            {
                _errorMessages.Add($"Order No: {_cmd.OrderNo}, already exist. Please set a different name.");
                return false;
            }

            // If same information exists apply same Procurement Vendor record
            _procurementVendor = context.ProcurementVendors
                .Where(i => i.VendorId == _cmd.ProcurementVendorDetails.VendorId &&
                    i.Name == _cmd.ProcurementVendorDetails.Name &&
                    i.SupplierReference == _cmd.ProcurementVendorDetails.SupplierReference)
                .Where(i => i.AddressStreet == _cmd.ProcurementVendorDetails.Address.Street &&
                    i.AddressCity == _cmd.ProcurementVendorDetails.Address.City &&
                    i.AddressCountry == _cmd.ProcurementVendorDetails.Address.Country &&
                    i.AddressState == _cmd.ProcurementVendorDetails.Address.State &&
                    i.AddressPostalCode == _cmd.ProcurementVendorDetails.Address.PostalCode)
                .FirstOrDefault();

            // If same information exists apply same Procurement Contact record
            _procurementContact = context.ProcurementContacts
                .Where(i => i.DeliveryId == _cmd.ProcurementContactDetails.DeliveryId &&
                    i.Name == _cmd.ProcurementContactDetails.Name &&
                    i.PhoneNumber == _cmd.ProcurementContactDetails.PhoneNumber &&
                    i.Instruction == _cmd.ProcurementContactDetails.Instructions)
                .Where(i => i.AddressStreet == _cmd.ProcurementContactDetails.Address.Street &&
                    i.AddressCity == _cmd.ProcurementContactDetails.Address.City &&
                    i.AddressCountry == _cmd.ProcurementContactDetails.Address.Country &&
                    i.AddressState == _cmd.ProcurementContactDetails.Address.State &&
                    i.AddressPostalCode == _cmd.ProcurementContactDetails.Address.PostalCode)
                .FirstOrDefault();

            if (_cmd.EntityType == EntityType.Project)
            {
                // Check Approval Path of Project
                var _project = context.Projects
                        .AsNoTracking()
                        .Include(project => project.EntityModuleApprovalPaths)
                        .Where(project => project.Id == _cmd.EntityId)
                        .AsEnumerable();

                if (_project.IsNullOrEmpty())
                {
                    _errorMessages.Add($"Error assigned entity {_cmd.EntityId} is not found.");
                    return false;
                }

                if (!_project.Any(project => project.EntityModuleApprovalPaths
                  .Any(path => path.TargetEntityType == EntityType.Procurement)))
                {
                    _errorMessages.Add($"Error no procurement approval path assigned on {Enum.GetName(_cmd.EntityType)}.");
                    return false;
                }
            }

            return !_cmd.EntityId.Equals(Guid.Empty);
        }

        private ICollection<ProcurementLineItem> CreateLineItems()
        {
            if (_cmd.LineItems.IsNullOrEmpty()) { return null; }

            var counter = 0;
            return _cmd.LineItems
                .Select(item => new ProcurementLineItem()
                {
                    ProcurementId = Guid.Empty,
                    ItemId = item.ItemId,
                    ItemType = item.ItemType,
                    Description = item.Description,
                    AccountAllocation = item.AccountAllocation,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Status = DeliveryStatus.Draft,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                }).ToArray();
        }

        private string GenerateOrderNo()
        {
            var context = (DbContext as AdministrationDbContext);
            var maximumCodeGenerated = (!_procurements.IsNullOrEmpty()) ? _procurements
                .Select(procurement =>
                {
                    var splittedCode = procurement.OrderNo?.Split("-");
                    var count = _procurements.Count;
                    if (splittedCode?.Length > 1)
                        int.TryParse(splittedCode.Last(), out count);
                    return count;
                }).Max() : 0;
            var nextTargetNo = maximumCodeGenerated + 1;
            var sequenceCode = nextTargetNo.ToString("D3");

            return CommonUtility.FormatOrderNo(GlobalConstants.ProcurementPO, sequenceCode);
        }
    }

    public class ProcurementCreateCommandModel
    {
        public string OrderNo { get; set; }
        public bool IsApplyGst { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public string Description { get; set; }
        public IEnumerable<Guid> RequestorUserIds { get; set; }
        public Guid CurrencyId { get; set; }
        public UnitOfMeasurementType? UnitOfMeasurement { get; set; }

        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public ProcurementVendorSaveDto ProcurementVendorDetails { get; set; }
        public ProcurementContactSaveDto ProcurementContactDetails { get; set; }
        public IEnumerable<ProcurementLineItemCreateCommandModel> LineItems { get; set; }
    }
}
