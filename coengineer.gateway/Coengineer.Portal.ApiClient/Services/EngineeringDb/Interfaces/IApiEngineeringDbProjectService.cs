using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiEngineeringDbProjectService : IApiClientBase
    {
        Task<Response<List<EngineeringDbProjectDto>>> GetProjectsAsync(
            EngineeringDbProjectsCriteriaDto criteria);

        Task<Response<EngineeringDbProjectDto>> GetProjectAsync(Guid id);

        Task<Response<IdResponseDto>> CreateProjectAsync(EngineeringDbProjectCreateDto payload);

        Task<Response<IdResponseDto>> UpdateProjectAsync(
            Guid id,
            EngineeringDbProjectUpdateDto payload);

        Task<Response<IdResponseDto>> PatchProjectAsync(
            Guid id,
            EngineeringDbProjectPatchDto payload);

        Task<Response<bool>> DeleteProjectAsync(Guid id);
    }
}
