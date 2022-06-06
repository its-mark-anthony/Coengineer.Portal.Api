using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserRoleAssignCommand : 
        IDbCommand2<UserRoleAssignCommandModel, IdResponseDto> { }

    public class UserRoleAssignCommand : 
        DbCommandBase2<UserRoleAssignCommandModel, IdResponseDto>,
        IUserRoleAssignCommand
    {
        private UserRole _userRole;
        private UserRole _createEntityRef;

        public UserRoleAssignCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new UserRole()
            {
                UserId = _cmd.UserId,
                RoleId = _cmd.RoleId,
            };
            await DbContext.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userRole = context.UserRoles
                .SingleOrDefault(user => user.UserId == _cmd.UserId &&
                                         user.RoleId == _cmd.RoleId);

            return Equals(_userRole, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) || Equals(_cmd.RoleId, Guid.Empty));
        }
    }

    public class UserRoleAssignCommandModel
    {
        public Guid UserId { get; set; }

        public Guid RoleId { get; set; }
    }
}
