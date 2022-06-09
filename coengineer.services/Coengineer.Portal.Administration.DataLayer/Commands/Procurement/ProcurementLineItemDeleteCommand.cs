using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementLineItemDeleteCommand : 
        IDbCommand2<ProcurementLineItemDeleteCommandModel> { }

    public class ProcurementLineItemDeleteCommand : 
        DbCommandBase2<ProcurementLineItemDeleteCommandModel>,
        IProcurementLineItemDeleteCommand
    {
        private ProcurementLineItem _procurementItem;

        public ProcurementLineItemDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_procurementItem));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurementItem = context.ProcurementLineItems
                .SingleOrDefault(p => p.Id == _cmd.ProcurementLineItemId);

            if (_procurementItem.Status != DeliveryStatus.Draft)
            {
                _errorMessages = new List<string>()
                { 
                    $"Cannot delete procurement line item with id: {_cmd.ProcurementLineItemId} due to its status.",
                };
                return false;
            }

            return !Equals(_procurementItem, null) &&
                !Equals(_cmd.ProcurementLineItemId, Guid.Empty);
        }
    }

    public class ProcurementLineItemDeleteCommandModel
    { 
        public Guid ProcurementLineItemId { get; set; }
    }
}
