using System;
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
        ProjectUpdateDto>
    {
        Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksAsync(
            DbRequest request);

        Task<ServiceCollectionResponse<ProjectTaskDto>> GetProjectTasksAsync(
            Guid id,
            DbRequest request);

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
            ProjectCriteria criteria);
    }
}
