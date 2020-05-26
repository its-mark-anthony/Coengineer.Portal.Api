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

        Task<ServiceEntityResponse<ProjectDto>> CreateProjectAsync(ProjectCreateDto dto);

        Task<ServiceEntityResponse<ProjectDto>> UpdateProjectAsync(Guid id, ProjectUpdateDto dto);

        Task<ServiceEntityResponse<ProjectDto>> DeleteProjectAsync(Guid id);

        Task<ServiceCollectionResponse<TaskSimpleDto>> GetTasksByIdsAsync(IdListDto ids);
    }
}
