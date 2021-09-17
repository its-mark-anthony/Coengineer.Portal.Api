using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project
{
    public interface ITaskService : IEntityServiceBase
    {
        Task<Response<List<ProjectDto>>> GetProjectsByTasks(ICollection<Guid> taskIds);

        Task<Response<EntitySummaryResponseDto>> GetTaskIdsByProjects(EntitySummaryRequestDto request);

        Task<Response<List<ProjectTaskDto>>> GetTasksAsync(Request<TasksCriteria> request);

        Task<Response<ProjectTaskDto>> GetTaskAsync(Guid id, Guid taskId);

        Task<Response<ProjectTaskDto>> DeleteTaskAsync(Guid id, Guid taskId);

        Task<Response<List<ProjectTaskDto>>> SaveTaskAsync(Guid id, ProjectTaskSaveListDto tasksPayload);

        Task<Response<ProjectTaskDto>> CreateTaskAsync(Guid id, ProjectTaskCreateDto createPayload);

        Task<Response<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload);
    }
}
