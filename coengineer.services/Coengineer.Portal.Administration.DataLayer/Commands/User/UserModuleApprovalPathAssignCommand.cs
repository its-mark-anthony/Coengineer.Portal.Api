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
        private UserModuleApprovalPath _userModuleApprovalPath;

        public UserModuleApprovalPathAssignCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new UserModuleApprovalPath()
            {
                UserId = _cmd.UserId,
                ModuleCode = _cmd.ModuleCode,
                ApprovalPathId = _cmd.ApprovalPathId,
            };
            await DbContext.AddAsync(createEntityRef);
            _result.Id = createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userModuleApprovalPath = context.UserModuleApprovalPaths
                .SingleOrDefault(user => user.UserId == _cmd.UserId &&
                                         user.ModuleCode == _cmd.ModuleCode &&
                                         user.ApprovalPathId == _cmd.ApprovalPathId);

            return Equals(_userModuleApprovalPath, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) ||
                  Equals(_cmd.ModuleCode, EntityType.None) ||
                  Equals(_cmd.ApprovalPathId, Guid.Empty));
        }
    }

    public class UserModuleApprovalPathAssignCommandModel
    {
        public Guid UserId { get; set; }

        public EntityType ModuleCode { get; set; }

        public Guid ApprovalPathId { get; set; }
    }
}
