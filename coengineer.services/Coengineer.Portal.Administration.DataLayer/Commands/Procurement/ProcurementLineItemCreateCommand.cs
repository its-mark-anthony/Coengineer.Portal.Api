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

    public class ProcurementLineItemCreateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<ProcurementLineItemCreateCommandModel, IdResponseDto>(dbContext, dbContext.UserContext),
        IProcurementLineItemCreateCommand
    {
        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new ProcurementLineItem()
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

            await DbContext.AddAsync(createEntityRef);
            _result.Id = createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var procurement = context.Procurements
                .SingleOrDefault(p => p.Id == _cmd.ProcurementId);
            if (procurement == null)
            {
                _errorMessages.Add($"Procurement record is not found.");
                return false;
            }


            return !Equals(_cmd.ProcurementId, Guid.Empty);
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
