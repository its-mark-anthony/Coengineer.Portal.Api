using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IEntityModuleApprovalPathDeleteCommand : 
        IDbCommand2<EntityModuleApprovalPathDeleteCommandModel> { }

    public class EntityModuleApprovalPathDeleteCommand : 
        DbCommandBase2<EntityModuleApprovalPathDeleteCommandModel>,
        IEntityModuleApprovalPathDeleteCommand
    {
        private EntityModuleApprovalPath _entityModuleApprovalPath;

        public EntityModuleApprovalPathDeleteCommand(
            AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_entityModuleApprovalPath));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var _entityModuleApprovalPath = context.EntityModuleApprovalPaths
                .SingleOrDefault(path => path.Id == _cmd.EntityModuleApprovalPathId);

            return !Equals(_entityModuleApprovalPath, null) &&
                !Equals(_cmd.EntityModuleApprovalPathId, Guid.Empty);
        }
    }

    public class EntityModuleApprovalPathDeleteCommandModel
    {
        public Guid EntityModuleApprovalPathId { get; set; }
    }
}