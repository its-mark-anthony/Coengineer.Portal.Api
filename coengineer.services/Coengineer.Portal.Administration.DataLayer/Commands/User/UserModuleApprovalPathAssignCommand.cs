using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserModuleApprovalPathAssignCommand : 
        IDbCommand2<UserModuleApprovalPathAssignCommandModel, IdResponseDto> { }

    public class UserModuleApprovalPathAssignCommand : 
        DbCommandBase2<UserModuleApprovalPathAssignCommandModel, IdResponseDto>,
        IUserModuleApprovalPathAssignCommand
    {
        private EntityModuleApprovalPath _userModuleApprovalPath;

        public UserModuleApprovalPathAssignCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new EntityModuleApprovalPath()
            {
                EntityId = _cmd.UserId,
                EntityType = EntityType.User,
                TargetEntityType = _cmd.TargetEntityType,
                ApprovalPathId = _cmd.ApprovalPathId,
            };
            await DbContext.AddAsync(createEntityRef);
            _result.Id = createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userModuleApprovalPath = context.EntityModuleApprovalPaths
                .SingleOrDefault(user => user.EntityId == _cmd.UserId &&
                                         user.EntityType == EntityType.User &&
                                         user.TargetEntityType == _cmd.TargetEntityType &&
                                         user.ApprovalPathId == _cmd.ApprovalPathId);

            return Equals(_userModuleApprovalPath, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) ||
                  Equals(_cmd.TargetEntityType, EntityType.None) ||
                  Equals(_cmd.ApprovalPathId, Guid.Empty));
        }
    }

    public class UserModuleApprovalPathAssignCommandModel
    {
        public Guid UserId { get; set; }

        public EntityType TargetEntityType { get; set; }

        public Guid ApprovalPathId { get; set; }
    }
}
