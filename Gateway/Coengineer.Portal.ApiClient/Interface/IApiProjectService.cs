using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectService
    {
        Task<ServiceCollectionResponse<ProjectDto>> GetProjectsAsync(DbRequest request);

        Task<ServiceEntityResponse<ProjectDetailsDto>> GetProjectAsync(Guid id);

        Task<ServiceEntityResponse<ProjectDto>> CreateProjectAsync(ProjectCreateDto payload);

        Task<ServiceEntityResponse<ProjectDto>> UpdateProjectAsync(Guid id, ProjectUpdateDto payload);

        Task<ServiceEntityResponse<ProjectDto>> DeleteProjectAsync(Guid id);

        Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksByIdsAsync(IdListDto ids);
    }
}
