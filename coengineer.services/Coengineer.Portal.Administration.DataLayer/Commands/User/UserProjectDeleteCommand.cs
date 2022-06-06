using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserProjectDeleteCommand : 
        IDbCommand2<UserProjectDeleteCommandModel> { }

    public class UserProjectDeleteCommand : 
        DbCommandBase2<UserProjectDeleteCommandModel>,
        IUserProjectDeleteCommand
    {
        private UserProject _userProject;

        public UserProjectDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_userProject));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userProject = context.UserProjects
                .SingleOrDefault(user => user.UserId == _cmd.UserId &&
                                         user.ProjectId == _cmd.ProjectId);

            return !Equals(_userProject, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) || Equals(_cmd.ProjectId, Guid.Empty));
        }
    }

    public class UserProjectDeleteCommandModel
    {
        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }
    }
}
