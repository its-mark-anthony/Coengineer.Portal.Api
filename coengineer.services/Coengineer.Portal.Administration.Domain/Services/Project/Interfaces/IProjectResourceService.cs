using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IProjectResourceService : IEntityServiceBase
    {
        Task<Response<List<ProjectResourceSummaryDto>>> GetProjectResourcesAsync(
            Guid projectId,
            ProjectResourceCriteriaDto criteria);

        Task<Response<IdResponseDto>> AssignProjectResourceAsync(
            Guid projectId,
            ProjectResourceAssignDto payload);

        Task<Response<bool>> RemoveProjectResourceAsync(
            Guid id,
            Guid projectId);

        Task<Response<IdResponseDto>> AssignUserOnProjectResourceByTaskIdsAsync(
            Guid userId,
            IEnumerable<Guid> taskIds);

        Task<Response<List<ProjectUserBillingDto>>> SearchProjectUserBillingsAsync(
            Guid id,
            ProjectUserBillingCriteriaDto criteria);

        Task<Response<ProjectUserBillingDto>> GetProjectUserBillingAsync(
            Guid id,
            Guid userId);
    }
}
