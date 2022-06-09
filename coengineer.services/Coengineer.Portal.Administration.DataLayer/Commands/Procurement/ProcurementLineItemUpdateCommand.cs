using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementLineItemUpdateCommand : 
        IDbCommand2<ProcurementLineItemUpdateCommandModel, IdResponseDto> { }

    public class ProcurementLineItemUpdateCommand : 
        DbCommandBase2<ProcurementLineItemUpdateCommandModel, IdResponseDto>,
        IProcurementLineItemUpdateCommand
    {
        private ProcurementLineItem _procurementItem;

        public ProcurementLineItemUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _procurementItem.ItemId = _cmd.ItemId;
            _procurementItem.ItemType = _cmd.ItemType;
            _procurementItem.Description = _cmd.Description;
            _procurementItem.AccountAllocation = _cmd.AccountAllocation;
            _procurementItem.Quantity = _cmd.Quantity;
            _procurementItem.UnitPrice = _cmd.UnitPrice;
            _procurementItem.Status = _cmd.Status;

            await Task.Run(() => DbContext.UpdateRange(_procurementItem));
            _result.Id = _procurementItem.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurementItem = context.ProcurementLineItems
                .SingleOrDefault(p => p.Id == _cmd.ProcurementLineItemId);

            return !Equals(_procurementItem, null) &&
                !Equals(_cmd.ProcurementLineItemId, Guid.Empty);
        }
    }

    public class ProcurementLineItemUpdateCommandModel
    { 
        public Guid ProcurementLineItemId { get; set; }
        public Guid ItemId { get; set; }
        public ProcurementItemType ItemType { get; set; }
        public string Description { get; set; }
        public AllocationType AccountAllocation { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DeliveryStatus Status { get; set; }
    }
}
