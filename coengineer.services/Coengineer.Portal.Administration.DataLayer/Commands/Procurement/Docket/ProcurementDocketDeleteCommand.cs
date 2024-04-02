using Coengineer.Portal.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementDocketDeleteCommand : 
        IDbCommand2<ProcurementDocketDeleteModel> { }

    public class ProcurementDocketDeleteCommand : 
        DbCommandBase2<ProcurementDocketDeleteModel>,
        IProcurementDocketDeleteCommand
    {
        private ProcurementDocket _dockets;

        public ProcurementDocketDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_dockets));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _dockets = context.ProcurementDockets
                .SingleOrDefault(attachment => attachment.Id == _cmd.ProcurementDocketId);

            return !Equals(_dockets, null) &&
                !Equals(_cmd.ProcurementDocketId, Guid.Empty);
        }
    }

    public class ProcurementDocketDeleteModel
    {
        public Guid ProcurementDocketId { get; set; }
    }
}
