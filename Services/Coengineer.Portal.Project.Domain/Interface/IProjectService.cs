using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.Domain
{
    public interface IProjectService : IEntityServiceBase
    {
        Task<Response<ProjectDetailsDto>> GetEntityAsync(Guid id);

        Task<Response<List<ProjectDto>>> GetEntitiesAsync(
            Request<ProjectsCriteria> request);

        Task<Response<ProjectDetailsDto>> CreateEntityAsync(
            ProjectCreateDto createPayload);

        Task<Response<ProjectDetailsDto>> UpdateEntityAsync(
            Guid id,
            ProjectUpdateDto updatePayload);

        Task<Response<ProjectDetailsDto>> DeleteEntityAsync(Guid id);

        Task<Response<List<ProjectDto>>> GetProjectsUsingTasks(
            Request<ProjectsCriteria> criteria);

        Task<Response<ProjectDto>> CloneEntityAsync(
            Guid id,
            ProjectCloneDto payload);

        Task<Response<List<ProjectTaskDto>>> GetTasksAsync(
            Request<TasksCriteria> request);

        Task<Response<ProjectTaskDto>> GetTaskAsync(
            Guid id,
            Guid taskId);

        Task<Response<ProjectTaskDto>> DeleteTaskAsync(
            Guid id,
            Guid taskId);

        Task<Response<List<ProjectTaskDto>>> SaveTaskAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload);

        Task<Response<ProjectTaskDto>> CreateTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload);

        Task<Response<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload);
    }
}
