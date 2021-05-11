using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectService : IApiClientFactoryBase<
        ProjectDto,
        ProjectDetailsDto,
        ProjectCreateDto,
        ProjectUpdateDto,
        ProjectsCriteria>
    {
        Task<Response<ProjectDto>> CloneProjectAsync(
            Guid id,
            ProjectCloneDto payload,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<ProjectTaskDto>>> SearchProjectTasksAsync(
            Guid id,
            TasksCriteria criteria);

        Task<Response<ProjectTaskDto>> GetProjectTaskAsync(
            Guid id,
            Guid taskId);

        Task<Response<List<ProjectTaskDto>>> SaveProjectTasksAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload);

        Task<Response<ProjectTaskDto>> CreateProjectTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload);

        Task<Response<ProjectTaskDto>> UpdateProjectTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload);

        Task<Response<ProjectTaskDto>> DeleteProjectTaskAsync(
            Guid id,
            Guid taskId);

        Task<Response<List<ProjectDto>>> SearchProjectsByTasks(
            ProjectsCriteria criteria);
    }
}
