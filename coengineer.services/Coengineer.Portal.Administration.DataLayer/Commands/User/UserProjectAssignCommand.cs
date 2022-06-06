using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserProjectAssignCommand : 
        IDbCommand2<UserProjectAssignCommandModel, IdResponseDto> { }

    public class UserProjectAssignCommand : 
        DbCommandBase2<UserProjectAssignCommandModel, IdResponseDto>,
        IUserProjectAssignCommand
    {
        private UserProject _userProject;

        public UserProjectAssignCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new UserProject()
            {
                UserId = _cmd.UserId,
                ProjectId = _cmd.ProjectId,
            };
            await DbContext.AddAsync(createEntityRef);
            _result.Id = createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userProject = context.UserProjects
                .SingleOrDefault(user => user.UserId == _cmd.UserId &&
                                         user.ProjectId == _cmd.ProjectId);

            return Equals(_userProject, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) || Equals(_cmd.ProjectId, Guid.Empty));
        }
    }

    public class UserProjectAssignCommandModel
    {
        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }
    }
}
