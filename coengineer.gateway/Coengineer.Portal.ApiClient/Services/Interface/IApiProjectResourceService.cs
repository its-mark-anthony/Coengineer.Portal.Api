using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectResourceService : IApiClientBase
    {
        Task<Response<List<ProjectResourceSummaryDto>>> GetProjectResourcesAsync(
            Guid projectId,
            ProjectResourceCriteriaDto request);

        Task<Response<IdResponseDto>> AssignProjectResourceAsync(
            Guid projectId,
            ProjectResourceAssignDto payload);

        Task<Response<bool>> RemoveProjectResourceAsync(
            Guid id,
            Guid projectId);

        Task<Response<List<ProjectUserBillingDto>>> SearchProjectUserBillingsAsync(
            Guid id,
            ProjectUserBillingCriteriaDto criteria);

        Task<Response<ProjectUserBillingDto>> GetProjectUserBillingAsync(
            Guid id,
            Guid userId);
    }
}
