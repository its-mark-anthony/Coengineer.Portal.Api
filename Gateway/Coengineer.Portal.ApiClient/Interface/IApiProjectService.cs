using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectService : IApiClientFactoryBase<
        ProjectDto,
        ProjectDetailsDto,
        ProjectCreateDto,
        ProjectUpdateDto,
        ProjectsCriteria>
    {
        Task<ServiceEntityResponse<ProjectDto>> CloneProjectAsync(
            Guid id,
            ProjectCloneDto payload,
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceCollectionResponse<ProjectTaskDto>> GetAllTasksAsync(
            DbRequest<TasksCriteria> request);

        Task<ServiceCollectionResponse<ProjectTaskDto>> GetProjectTasksAsync(
            Guid id,
            DbRequest<TasksCriteria> request);

        Task<ServiceEntityResponse<ProjectTaskDto>> GetProjectTaskAsync(
            Guid id,
            Guid taskId);

        Task<ServiceCollectionResponse<ProjectTaskDto>> SaveProjectTasksAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload);

        Task<ServiceEntityResponse<ProjectTaskDto>> CreateProjectTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload);

        Task<ServiceEntityResponse<ProjectTaskDto>> UpdateProjectTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload);

        Task<ServiceEntityResponse<ProjectTaskDto>> DeleteProjectTaskAsync(
            Guid id,
            Guid taskId);

        Task<ServiceCollectionResponse<ProjectDto>> SearchProject(
            ProjectsCriteria criteria);
    }
}
