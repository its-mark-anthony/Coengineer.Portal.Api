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
            _entityModuleApprovalPath.ModuleCode = _cmd.ModuleCode;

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
                .SingleOrDefault(path => path.EntityId == _cmd.EntityId &&
                    path.EntityType == _cmd.EntityType &&
                    path.ApprovalPathId == _cmd.ApprovalPathId &&
                    path.ModuleCode == _cmd.ModuleCode);

            return true;
        }
    }

    public class EntityModuleApprovalPathSaveCommandModel
    {
        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public Guid ApprovalPathId { get; set; }
        public EntityType ModuleCode { get; set; }
    }
}