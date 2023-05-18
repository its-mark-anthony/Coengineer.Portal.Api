using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ProjectTaskMapping
    {
        public static ProjectTaskDto MapToProjectTaskDto(ProjectTask task)
        {
            return task == null ? null : new ProjectTaskDto
            {
                Id = task.Id,
                Name = task.Name,
                Code = task.Code,
                Description = task.Description,
                AllowTimeEntry = task.AllowTimeEntry,
                DisplayOrder = task.DisplayOrder,
                Tasks = MapToProjectTaskDtoList(task.Tasks),
                ActualHours = task.TimesheetEntries?.Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut)),
            };
        }

        public static List<ProjectTaskDto> MapToProjectTaskDtoList(IEnumerable<ProjectTask> tasks)
        {
            if (tasks.IsNullOrEmpty()) return null;

            return tasks
                .Select(task => MapToProjectTaskDto(task))
                .ToList();
        }
    }
}
