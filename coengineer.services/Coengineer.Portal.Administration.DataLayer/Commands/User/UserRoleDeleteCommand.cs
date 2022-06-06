using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserRoleDeleteCommand : 
        IDbCommand2<UserRoleDeleteCommandModel> { }

    public class UserRoleDeleteCommand : 
        DbCommandBase2<UserRoleDeleteCommandModel>,
        IUserRoleDeleteCommand
    {
        private UserRole _userRole;

        public UserRoleDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_userRole));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userRole = context.UserRoles
                .SingleOrDefault(user => user.UserId == _cmd.UserId &&
                                         user.RoleId == _cmd.RoleId);

            return !Equals(_userRole, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) || Equals(_cmd.RoleId, Guid.Empty));
        }
    }

    public class UserRoleDeleteCommandModel
    {
        public Guid UserId { get; set; }

        public Guid RoleId { get; set; }
    }
}
