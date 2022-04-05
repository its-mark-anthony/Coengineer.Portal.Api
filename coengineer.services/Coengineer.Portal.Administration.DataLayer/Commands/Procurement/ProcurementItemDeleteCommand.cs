using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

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

            return !Equals(_procurementItem, null) &&
                !Equals(_cmd.ProcurementItemId, Guid.Empty);
        }
    }

    public class ProcurementItemDeleteCommandModel
    { 
        public Guid ProcurementItemId { get; set; }
    }
}
