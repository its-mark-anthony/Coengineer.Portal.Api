using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserDeleteCommand :
        IDbCommand2<UserDeleteCommandModel> { }

    public class UserDeleteCommand :
        DbCommandBase2<UserDeleteCommandModel>, IUserDeleteCommand
    {
        private User _user;

        public UserDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_user));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _user = context.Users
                .SingleOrDefault(user => user.Id == _cmd.UserId);

            return _user != null && _user.Id != Guid.Empty;
        }
    }

    public class UserDeleteCommandModel
    {
        public Guid UserId { get; set; }
    }
}
