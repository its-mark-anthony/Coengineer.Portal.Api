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
    public interface IProcurementUpdateCommand : 
        IDbCommand2<ProcurementUpdateCommandModel, Procurement> { }

    public class ProcurementUpdateCommand : 
        DbCommandBase2<ProcurementUpdateCommandModel, Procurement>,
        IProcurementUpdateCommand
    {
        private Procurement _procurement;

        public ProcurementUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _procurement.IsApplyGst = _cmd.IsApplyGst;
            _procurement.OrderDate = _cmd.OrderDate;
            _procurement.DeliveryDate = _cmd.DeliveryDate;
            _procurement.Description = _cmd.Description;

            _procurement.Delivery ??= new Delivery();
            _procurement.DeliveryId = _cmd.Delivery?.Id ?? Guid.Empty;
            _procurement.Delivery.Id = _cmd.Delivery?.Id ?? Guid.Empty;
            _procurement.Delivery.ContactUserName = _cmd.Delivery?.ContactUserName;
            _procurement.Delivery.ContactUserId = _cmd.Delivery?.ContactUserId;
            _procurement.Delivery.ContactPhone = _cmd.Delivery?.ContactPhone;
            _procurement.Delivery.AddressStreet = _cmd.Delivery?.Address?.Street;
            _procurement.Delivery.AddressCity = _cmd.Delivery?.Address?.City;
            _procurement.Delivery.AddressState = _cmd.Delivery?.Address?.State;
            _procurement.Delivery.AddressPostalCode = _cmd.Delivery?.Address?.PostalCode;
            _procurement.Delivery.AddressCountry = _cmd.Delivery?.Address?.Country;
            _procurement.Delivery.Instructions = _cmd.Delivery?.Instructions;

            _procurement.Vendor ??= new Vendor();
            _procurement.VendorId = _cmd.Vendor?.Id ?? Guid.Empty;
            _procurement.Vendor.Id = _cmd.Vendor?.Id ?? Guid.Empty;
            _procurement.Vendor.Name = _cmd.Vendor?.Name;
            _procurement.Vendor.SupplierReference = _cmd.Vendor?.SupplierReference;
            _procurement.Vendor.AddressStreet = _cmd.Vendor?.Address?.Street;
            _procurement.Vendor.AddressCity = _cmd.Vendor?.Address?.City;
            _procurement.Vendor.AddressState = _cmd.Vendor?.Address?.State;
            _procurement.Vendor.AddressPostalCode = _cmd.Vendor?.Address?.PostalCode;
            _procurement.Vendor.AddressCountry = _cmd.Vendor?.Address?.Country;

            // Update user name for User Id
            if (!Equals(_procurement.Delivery?.ContactUserId, null))
            {
                var context = (DbContext as AdministrationDbContext);
                var userInfo = context.Users
                    .AsNoTracking()
                    .Where(user => user.Id == _cmd.Delivery.ContactUserId)
                    .ToList();
                if (!userInfo.IsNullOrEmpty())
                    _procurement.Delivery.ContactUserName = userInfo.FirstOrDefault()
                        .GenerateDisplayName();
            }

            // Remove not existing
            var removeLineItems = _procurement.LineItems
                .Where(item => !_cmd.LineItems.Any(saveItem => item.Id.Equals(saveItem.Id)));

            if (removeLineItems != null && removeLineItems.Any())
            {
                DbContext.RemoveRange(removeLineItems);
            }

            var counter = 0;
            foreach(var saveItem in _cmd.LineItems)
            {
                // Skip existing
                if (_procurement.LineItems.Any(item => item.Id == saveItem.Id))
                {
                    continue;
                }
                // Add new items
                _procurement.LineItems.Add(new ProcurementLineItem
                {
                    ProcurementId = _procurement.Id,
                    ItemId = saveItem.ItemId,
                    ItemType = saveItem.ItemType,
                    Description = saveItem.Description,
                    AccountAllocation = saveItem.AccountAllocation,
                    Quantity = saveItem.Quantity,
                    UnitPrice = saveItem.UnitPrice,
                    Status = DeliveryStatus.Draft,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                });
            }

            await Task.Run(() => { DbContext.UpdateRange(_procurement); });

            _result = _procurement;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurement = context.Procurements
                .Include(entity => entity.Delivery)
                .Include(entity => entity.Vendor)
                    .ThenInclude(vendor => vendor.Attachments)
                .Include(entity => entity.LineItems)
                .Where(p => p.Id == _cmd.ProcurementId)
                .FirstOrDefault();

            return !Equals(_procurement, null) && _procurement.Id != Guid.Empty;
        }
    }

    public class ProcurementUpdateCommandModel
    {
        public Guid ProcurementId { get; set; }
        public bool IsApplyGst { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public string Description { get; set; }
        public IEnumerable<string> RequestorEmails { get; set; }

        public DeliverySaveDto Delivery { get; set; }
        public VendorSaveDto Vendor { get; set; }
        public IEnumerable<ProcurementLineItemSaveModel> LineItems { get; set; }
    }

    public class ProcurementLineItemSaveModel
    {
        public Guid? Id { get; set; }

        public Guid ItemId { get; set; }
        public ProcurementItemType ItemType { get; set; }
        public string Description { get; set; }
        public AllocationType AccountAllocation { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
