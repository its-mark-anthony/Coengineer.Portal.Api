using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Project.Domain
{
    public class TaskActualHoursUpdateEventHandler : IIntegrationEventHandler<TaskActualHoursUpdateEvent>
    {
        private readonly ProjectDbContext _context;
        private readonly ILogger<TaskActualHoursUpdateEventHandler> _logger;

        public TaskActualHoursUpdateEventHandler(
            ProjectDbContext context,
            ILogger<TaskActualHoursUpdateEventHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async System.Threading.Tasks.Task Handle(TaskActualHoursUpdateEvent @event)
        {
            var tasksForUpdate = new List<Task>();

            foreach (var taskDurationUpdate in @event.TaskDurationUpdates)
            {
                var request = new DbRequest<TasksCriteria>(new TasksCriteria()
                {
                    Id = taskDurationUpdate.Id,
                    IncludeTasks = true,
                    SortTasks = true
                });
                var getQuery = new GetTasksQuery(_context, request);
                var getResponse = await getQuery.ExecuteQueryAsync();
                if (getResponse.Failed)
                {
                    _logger.LogError(Resource.GetString(CoreResource.RetrieveByIdError, taskDurationUpdate.Id));
                    continue;
                }

                var task = getResponse.Result.FirstOrDefault();
                task.ActualHours = task.ActualHours.HasValue ? task.ActualHours.Value : 0;
                task.ActualHours += taskDurationUpdate.ActualHours;

                tasksForUpdate.Add(task);
            }

            var updateCommand = new UpdateEntitiesCommand<Task>(_context, tasksForUpdate.ToArray());
            var updateResponse = await updateCommand.ExecuteAsync();
            if (updateResponse.Failed)
            {
                _logger.LogError(Resource.GetString(CoreResource.UpdateEntityError));
                throw new Exception(Resource.GetString(ProjectResource.TaskUpdateError));
            }
        }
    }
}
