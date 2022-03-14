using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IProjectService : IEntityServiceBase
    {
        Task<Response<ProjectDetailsDto>> GetProjectAsync(Guid id);

        Task<Response<List<ProjectDto>>> GetProjectsAsync(
            Request<ProjectsCriteria> request);

        Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto createPayload);

        Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto updatePayload);

        Task<Response<ProjectDetailsDto>> DeleteProjectAsync(Guid id);

        Task<Response<ProjectDto>> CloneEntityAsync(
            Guid id,
            ProjectCloneDto payload);
    }
}
