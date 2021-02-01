using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public static class TaskUtility
    {
        public static IEnumerable<ProjectTaskDto> GetAllTasks(IEnumerable<ProjectTaskDto> tasks)
        {
            var allTasks = new List<ProjectTaskDto>();
            if (tasks.IsNullOrEmpty())
                return allTasks;

            foreach (var task in tasks)
            {
                var subTasks = GetAllTasks(task.Tasks);
                allTasks.AddRange(subTasks);
                allTasks.Add(task);
            }
            return allTasks;
        }

        public static void UpdateTaskActualHours(IEnumerable<ProjectTaskDto> tasks,
            IEnumerable<TaskActualHoursDto> taskActualHoursList)
        {
            if (tasks.IsNullOrEmpty())
                return;

            foreach (var task in tasks)
            {
                var taskDuration = taskActualHoursList
                    .FirstOrDefault(taskActualHours => taskActualHours.Id.Equals(task.Id));
                if (taskDuration != null)
                    task.ActualHours = taskDuration.ActualHours;
                else
                    task.ActualHours = 0;

                UpdateTaskActualHours(task.Tasks, taskActualHoursList);
            }
        }
    }
}
