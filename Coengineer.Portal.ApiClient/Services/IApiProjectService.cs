using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectService
    {
        Task<ServiceCollectionResponse<ProjectDto>> GetProjectsAsync();

        Task<ServiceCollectionResponse<ProjectDto>> SearchProjectsAsync(DbRequest request);

        Task<ServiceEntityResponse<ProjectDetailsDto>> GetProjectAsync(Guid id);
    }
}
