using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementItemDeleteCommand : 
        IDbCommand2<ProcurementItemDeleteCommandModel> { }

    public class ProcurementItemDeleteCommand : 
        DbCommandBase2<ProcurementItemDeleteCommandModel>,
        IProcurementItemDeleteCommand
    {
        private ProcurementItem _procurementItem;

        public ProcurementItemDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_procurementItem));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurementItem = context.ProcurementItems
                .SingleOrDefault(p => p.Id == _cmd.ProcurementItemId);

            if (_procurementItem.Status != DeliveryStatus.Draft)
            {
                _errorMessages = new List<string>()
                { 
                    $"Cannot delete procurement item with id: {_cmd.ProcurementItemId} due to its status.",
                };
                return false;
            }

            return !Equals(_procurementItem, null) &&
                !Equals(_cmd.ProcurementItemId, Guid.Empty);
        }
    }

    public class ProcurementItemDeleteCommandModel
    { 
        public Guid ProcurementItemId { get; set; }
    }
}
