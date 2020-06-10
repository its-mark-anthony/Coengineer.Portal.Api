using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Project
{
    public interface IProjectService : IEntityService
    {
        Task<ServiceCollectionResponse<ProjectDto>> GetProjectsAsync(DbRequest request);

        Task<ServiceEntityResponse<ProjectDetailsDto>> GetProjectAsync(Guid id);

        Task<ServiceEntityResponse<ProjectDetailsDto>> CreateProjectAsync(ProjectCreateDto createEntity);

        Task<ServiceEntityResponse<ProjectDetailsDto>> UpdateProjectAsync(Guid id, ProjectUpdateDto updateEntity);

        Task<ServiceEntityResponse<ProjectDto>> DeleteProjectAsync(Guid id);
    }
}
