using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserActivateCommand : 
        IDbCommand2<BaseCriteria, IdResponseDto> { }

    public class UserActivateCommand : 
        DbCommandBase2<BaseCriteria, IdResponseDto>,
        IUserActivateCommand
    {
        private User _user;

        public UserActivateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _user.IsActive = true;

            await Task.Run(() => DbContext.UpdateRange(_user));

            _result.Id = _user.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _user = context.Users
                .SingleOrDefault(user => user.Id == _cmd.Id);

            return !Equals(_user, null) &&
                !Equals(_cmd.Id, Guid.Empty);
        }
    }
}
