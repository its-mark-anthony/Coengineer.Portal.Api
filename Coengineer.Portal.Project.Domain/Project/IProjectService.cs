using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Project.Domain
{
    public interface IProjectService : IEntityService
    {
        Task<ServiceCollectionResponse<ProjectDto>> GetProjectsAsync();

        Task<ServiceCollectionResponse<ProjectDto>> SearchProjectsAsync(DbRequest request);

        Task<ServiceEntityResponse<ProjectDetailsDto>> GetProjectAsync(Guid id);

        Task<ServiceEntityResponse<ProjectDetailsDto>> CreateProjectAsync(ProjectCreateDto createEntity);

        Task<ServiceEntityResponse<ProjectDetailsDto>> UpdateProjectAsync(Guid id, ProjectUpdateDto updateEntity);

        Task<ServiceEntityResponse<ProjectDetailsDto>> DeleteProjectAsync(Guid id);
    }
}
