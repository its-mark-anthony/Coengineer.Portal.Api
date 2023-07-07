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
        private ProcurementLineItem _procuremenLinetItem;

        public ProcurementLineItemUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _procuremenLinetItem.ItemId = _cmd.ItemId;
            _procuremenLinetItem.ItemType = _cmd.ItemType;
            _procuremenLinetItem.Description = _cmd.Description;
            _procuremenLinetItem.AccountAllocation = _cmd.AccountAllocation;
            _procuremenLinetItem.Quantity = _cmd.Quantity;
            _procuremenLinetItem.UnitPrice = _cmd.UnitPrice;
            _procuremenLinetItem.Status = _cmd.Status;

            await Task.Run(() => DbContext.UpdateRange(_procuremenLinetItem));
            _result.Id = _procuremenLinetItem.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procuremenLinetItem = context.ProcurementLineItems
                .SingleOrDefault(p => p.Id == _cmd.ProcurementLineItemId);

            return !Equals(_procuremenLinetItem, null) &&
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
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DeliveryStatus Status { get; set; }
    }
}
