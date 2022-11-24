using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectResourceCreateCommand :
        IDbCommand2<ProjectResourceCreateCommandModel, IdResponseDto>
    { }

    public class ProjectResourceCreateCommand :
        DbCommandBase2<ProjectResourceCreateCommandModel, IdResponseDto>,
        IProjectResourceCreateCommand
    {
        private ProjectResource _createEntityRef;

        public ProjectResourceCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ProjectResource()
            {
                ProjectId = _cmd.ProjectId,
                ProjectTaskId = _cmd.TaskId,
                UserId = _cmd.UserId
            };

            await DbContext.AddAsync(_createEntityRef);

            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var IsProjectExist = context.Projects.Any(project => project.Id.Equals(_cmd.ProjectId));
            var IsTaskExist = context.ProjectTasks.Any(task => task.Id.Equals(_cmd.TaskId));
            var IsUserExist = context.Users.Any(user => user.Id.Equals(_cmd.UserId));

            var recordAlreadyExist = context.ProjectResources
                .Any(resource => resource.ProjectId.Equals(_cmd.ProjectId) &&
                resource.ProjectTaskId.Equals(_cmd.TaskId) &&
                resource.UserId.Equals(_cmd.UserId));
            if (recordAlreadyExist)
                _errorMessages.Add($"User with id {_cmd.UserId} is already assigned to the task.");

            return IsProjectExist && IsTaskExist && IsUserExist && !recordAlreadyExist;
        }
    }

    public class ProjectResourceCreateCommandModel
    {
        public Guid ProjectId { get; set; }

        public Guid UserId { get; set; }

        public Guid TaskId { get; set; }
    }
}
