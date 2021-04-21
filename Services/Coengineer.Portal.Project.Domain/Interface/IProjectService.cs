using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.Domain
{
    public interface IProjectService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<ProjectDetailsDto>> GetEntityAsync(Guid id);

        Task<ServiceCollectionResponse<ProjectDto>> GetEntitiesAsync(
            Request<ProjectsCriteria> request);

        Task<ServiceEntityResponse<ProjectDetailsDto>> CreateEntityAsync(
            ProjectCreateDto createPayload);

        Task<ServiceEntityResponse<ProjectDetailsDto>> UpdateEntityAsync(
            Guid id,
            ProjectUpdateDto updatePayload);

        Task<ServiceEntityResponse<ProjectDetailsDto>> DeleteEntityAsync(Guid id);

        Task<ServiceCollectionResponse<ProjectDto>> GetProjectsUsingTasks(
            Request<ProjectsCriteria> criteria);

        Task<ServiceEntityResponse<ProjectDto>> CloneEntityAsync(
            Guid id,
            ProjectCloneDto payload);

        Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksAsync(
            Request<TasksCriteria> request);

        Task<ServiceEntityResponse<ProjectTaskDto>> GetTaskAsync(
            Guid id,
            Guid taskId);

        Task<ServiceEntityResponse<ProjectTaskDto>> DeleteTaskAsync(
            Guid id,
            Guid taskId);

        Task<ServiceCollectionResponse<ProjectTaskDto>> SaveTaskAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload);

        Task<ServiceEntityResponse<ProjectTaskDto>> CreateTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload);

        Task<ServiceEntityResponse<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload);
    }
}
