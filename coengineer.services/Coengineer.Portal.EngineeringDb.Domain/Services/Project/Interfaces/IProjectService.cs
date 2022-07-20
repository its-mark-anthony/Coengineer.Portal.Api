using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public interface IProjectService : IEntityServiceBase
    {
        Task<Response<List<EngineeringDbProjectDto>>> GetProjectsAsync(
            EngineeringDbProjectsCriteriaDto criteria);

        Task<Response<EngineeringDbProjectDto>> GetProjectAsync(Guid id);

        Task<Response<IdResponseDto>> CreateProjectAsync(EngineeringDbProjectCreateDto payload);

        Task<Response<IdResponseDto>> UpdatProjectAsync(
            Guid id,
            EngineeringDbProjectUpdateDto payload);

        Task<Response<IdResponseDto>> PatchProjectAsync(
            Guid id,
            EngineeringDbProjectPatchDto patch);

        Task<Response<bool>> DeleteProjectAsync(Guid id);
    }
}
