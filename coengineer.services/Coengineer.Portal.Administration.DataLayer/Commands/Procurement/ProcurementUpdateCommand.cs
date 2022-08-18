using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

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

            await Task.Run(() => { DbContext.Update(_procurement); });

            _result = _procurement;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurement = context.Procurements
                .AsNoTracking()
                .Include(entity => entity.Delivery)
                .Include(entity => entity.Vendor)
                    .ThenInclude(vendor => vendor.Attachments)
                .Where(p => p.Id == _cmd.ProcurementId)
                .FirstOrDefault();

            return !Equals(_procurement, null) && _procurement.Id != Guid.Empty;
        }
    }

    public class ProcurementUpdateCommandModel
    {
        public Guid ProcurementId { get; set; }
        public bool IsApplyGst { get; set; }
        public Instant OrderDate { get; set; }
        public Instant DeliveryDate { get; set; }
        public string Description { get; set; }
        public DeliverySaveDto Delivery { get; set; }
        public VendorSaveDto Vendor { get; set; }
    }
}
