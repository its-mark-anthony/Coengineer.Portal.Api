using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Project.Service
{
    public interface IProjectService : IEntityService
    {
        Task<ServiceEntityResponse<ProjectDetailsDto>> GetProject(Guid id);

        Task<ServiceCollectionResponse<ProjectDetailsDto>> GetProjects(DbRequest request);

        Task<ServiceEntityResponse<ProjectDto>> CreateProject(ProjectCreateDto createEntity);

        Task<ServiceEntityResponse<ProjectDto>> UpdateProject(Guid id, ProjectUpdateDto updateEntity);

        Task<ServiceEntityResponse<ProjectDto>> DeleteProject(Guid id);
    }
}
