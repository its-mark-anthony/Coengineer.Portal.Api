using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IEntityModuleApprovalPathSaveCommand : 
        IDbCommand2<EntityModuleApprovalPathSaveCommandModel, IdResponseDto> { }

    public class EntityModuleApprovalPathSaveCommand : 
        DbCommandBase2<EntityModuleApprovalPathSaveCommandModel, IdResponseDto>,
        IEntityModuleApprovalPathSaveCommand
    {
        private EntityModuleApprovalPath _entityModuleApprovalPath;

        public EntityModuleApprovalPathSaveCommand(
            AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _entityModuleApprovalPath ??= new EntityModuleApprovalPath();

            _entityModuleApprovalPath.EntityId = _cmd.EntityId;
            _entityModuleApprovalPath.EntityType = _cmd.EntityType;
            _entityModuleApprovalPath.ApprovalPathId = _cmd.ApprovalPathId;
            _entityModuleApprovalPath.TargetEntityType = _cmd.TargetEntityType;

            if (_entityModuleApprovalPath.Id != Guid.Empty)
                await Task.Run(() => { DbContext.Update(_entityModuleApprovalPath); });
            else
                await Task.Run(() => { DbContext.AddAsync(_entityModuleApprovalPath); });

            _result.Id = _entityModuleApprovalPath.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var approvalPath = context.ApprovalPaths
                .SingleOrDefault(path => path.Id == _cmd.ApprovalPathId);
            if (Equals(approvalPath, null)) { return false; }

            _entityModuleApprovalPath = context.EntityModuleApprovalPaths
                .FirstOrDefault(path => path.EntityId == _cmd.EntityId &&
                    path.EntityType == _cmd.EntityType &&
                    path.TargetEntityType == _cmd.TargetEntityType);

            return true;
        }
    }

    public class EntityModuleApprovalPathSaveCommandModel
    {
        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public Guid ApprovalPathId { get; set; }
        public EntityType TargetEntityType { get; set; }
    }
}