using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectService : IApiClientBase
    {
        Task<Response<List<ProjectDto>>> GetProjectsAsync(
            ProjectsCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<IdResponseDto>> CloneProjectAsync(
            Guid id,
            ProjectCloneDto payload,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<ProjectDetailsDto>> GetProjectAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<IdResponseDto>> CreateProjectAsync(
            ProjectCreateDto payload);

        Task<Response<IdResponseDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto payload);

        Task<Response<IdResponseDto>> PatchProjectAsync(
            Guid id,
            ProjectPatchDto payload);

        Task<Response<bool>> DeleteProjectAsync(
            Guid id);

        Task<Response<ProjectCashflowDto>> GetProjectCashflowAsync(ProjectCashflowCriteriaDto criteria);

        Task<Response<List<ProjectUtilisationDto>>> GetProjectUtilisationAsync(ProjectUtilisationCriteriaDto criteria);

        Task<Response<List<ProjectRevenueDto>>> GetProjectRevenueAsync(ProjectRevenueCriteriaDto criteria);

        Task<Response<List<ProjectSummaryDto>>> GetProjectSummariesAsync(ProjectSummaryCriteriaDto criteria);

        Task<Response<ProjectSummaryDto>> GetProjectSummaryAsync(Guid id);

        Task<Response<List<ProjectDto>>> SearchProjectsAsync(ProjectsCriteriaDto criteria);

        Task<Response<ProjectInvoiceSummaryDto>> GetProjectInvoicesSummaryAsync(Guid id);

        Task<Response<List<ProjectIncomeSummaryDto>>> GetProjectIncomeSummaryAsync(Guid id, ProjectIncomeSummaryFilterDto filter);

        #region Project Client
        /// <summary>
        /// Get company client detail for the project
        /// </summary>
        /// <param name="id">Id of the client.</param>
        /// <returns>Company client details.</returns>
        Task<Response<ClientDto>> GetProjectClientDetailAsync(Guid id);
        #endregion
    }
}
