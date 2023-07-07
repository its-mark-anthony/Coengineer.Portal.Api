using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementLineItemCreateCommand :
        IDbCommand2<ProcurementLineItemCreateCommandModel, IdResponseDto>
    { }

    public class ProcurementLineItemCreateCommand :
        DbCommandBase2<ProcurementLineItemCreateCommandModel, IdResponseDto>,
        IProcurementLineItemCreateCommand
    {
        private Procurement _procurement;
        private ProcurementLineItem _createEntityRef;

        public ProcurementLineItemCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ProcurementLineItem()
            {
                ProcurementId = _cmd.ProcurementId,
                ItemId = _cmd.ItemId,
                ItemType = _cmd.ItemType,
                Description = _cmd.Description,
                AccountAllocation = _cmd.AccountAllocation,
                Quantity = _cmd.Quantity,
                UnitPrice = _cmd.UnitPrice,
                Status = DeliveryStatus.Draft
            };

            await DbContext.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurement = context.Procurements
                .SingleOrDefault(p => p.Id == _cmd.ProcurementId);

            return !Equals(_procurement, null) &&
                !Equals(_cmd.ProcurementId, Guid.Empty);
        }
    }

    public class ProcurementLineItemCreateCommandModel
    {
        public Guid ProcurementId { get; set; }
        public Guid ItemId { get; set; }
        public ProcurementItemType ItemType { get; set; }
        public string Description { get; set; }
        public AllocationType AccountAllocation { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
