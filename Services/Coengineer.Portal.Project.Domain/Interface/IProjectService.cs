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
        Task<Response<ProjectDetailsDto>> GetProjectAsync(Guid id);

        Task<Response<List<ProjectDto>>> GetProjectsAsync(
            Request<ProjectsCriteria> request);

        Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto createPayload);

        Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto updatePayload);

        Task<Response<ProjectDetailsDto>> DeleteProjectAsync(Guid id);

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
