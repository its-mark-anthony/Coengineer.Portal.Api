using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectResourceAssignCommand :
        IDbCommand2<ProjectResourceAssignCommandModel, IdResponseDto>
    { }

    public class ProjectResourceAssignCommand :
        DbCommandBase2<ProjectResourceAssignCommandModel, IdResponseDto>,
        IProjectResourceAssignCommand
    {
        private List<ProjectTask> _projectTasksNotAssigned = new List<ProjectTask>();

        public ProjectResourceAssignCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var _createEntityRef = new List<ProjectResource>();

            if (!_projectTasksNotAssigned.Any()) { return; }

            foreach (var task in _projectTasksNotAssigned)
            {
                _createEntityRef.Add(new ProjectResource()
                {
                    ProjectId = task.ProjectId,
                    ProjectTaskId = task.Id,
                    UserId = _cmd.UserId
                });
            }

            await DbContext.AddRangeAsync(_createEntityRef);
            _result.Id = _createEntityRef.FirstOrDefault().ProjectId;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var existingResources = context.ProjectResources.AsNoTracking()
                .Where(resource => resource.UserId.Equals(_cmd.UserId));

            var tasks = context.ProjectTasks.AsNoTracking()
                .Where(projectTask => _cmd.TaskIds.Contains(projectTask.Id));

            var mainIds = new List<Guid>();

            mainIds.AddRange(tasks.Where(t => !t.ParentTaskId.HasValue).Select(t => t.Id));
            mainIds.AddRange(GetParentTaskIds(context, tasks.Where(t => t.ParentTaskId.HasValue).Select(t => t.ParentTaskId.Value)));

            _projectTasksNotAssigned = context.ProjectTasks.AsNoTracking()
                .Where(projectTask => mainIds.Contains(projectTask.Id))
                .Where(projecTask => !existingResources.Any(r => r.ProjectTaskId.Equals(projecTask.Id)))
                .ToList();

            return true;
        }

        private List<Guid> GetParentTaskIds(AdministrationDbContext context, IQueryable<Guid> parentTaskIds)
        {
            var taskIds = new List<Guid>();

            var currentTasks = context.ProjectTasks.AsNoTracking()
                .Where(projectTask => parentTaskIds.Contains(projectTask.Id));

            var parentTask = currentTasks.Where(t => t.ParentTaskId.HasValue).Select(t => t.ParentTaskId.Value);
            if (parentTask.Any())
            {
                taskIds.AddRange(GetParentTaskIds(context, parentTask));
            }

            taskIds.AddRange(currentTasks.Where(t => !t.ParentTaskId.HasValue).Select(t => t.Id));
            return taskIds;
        }
    }

    public class ProjectResourceAssignCommandModel
    {
        public Guid UserId { get; set; }
        public IEnumerable<Guid> TaskIds { get; set; }
    }
}
