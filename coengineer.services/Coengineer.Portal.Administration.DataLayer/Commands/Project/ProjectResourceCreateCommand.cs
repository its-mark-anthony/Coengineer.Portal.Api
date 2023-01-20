using System;
using System.Collections.Generic;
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
        private List<ProjectResource> _createEntityRef = new List<ProjectResource>();

        public ProjectResourceCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            foreach(var userId in _cmd.UserIds)
            {
                _createEntityRef.Add(new ProjectResource()
                {
                    ProjectId = _cmd.ProjectId,
                    ProjectTaskId = _cmd.TaskId,
                    UserId = userId
                });
            }

            await DbContext.AddRangeAsync(_createEntityRef);

            _result.Id = _createEntityRef.FirstOrDefault().ProjectId;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var IsProjectExist = context.Projects.Any(project => project.Id.Equals(_cmd.ProjectId));
            var IsTaskExist = context.ProjectTasks.Any(task => task.Id.Equals(_cmd.TaskId));
            var IsUserExist = context.Users.Any(user => _cmd.UserIds.Contains(user.Id));

            var recordAlreadyExist = context.ProjectResources
                .Any(resource => resource.ProjectId.Equals(_cmd.ProjectId) &&
                resource.ProjectTaskId.Equals(_cmd.TaskId) &&
                _cmd.UserIds.Contains(resource.UserId));
            if (recordAlreadyExist)
                _errorMessages.Add($"One or more users were already assigned to the task.");

            return IsProjectExist && IsTaskExist && IsUserExist && !recordAlreadyExist;
        }
    }

    public class ProjectResourceCreateCommandModel
    {
        public Guid ProjectId { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public Guid TaskId { get; set; }
    }
}
