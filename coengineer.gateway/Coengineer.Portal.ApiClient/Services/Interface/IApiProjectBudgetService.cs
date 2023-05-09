using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectBudgetService : IApiClientBase
    {
        Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetsAsync(
            Guid projectId,
            ProjectBudgetCriteriaDto request);

        Task<Response<IdResponseDto>> CreateProjectBudgetsAsync(
            Guid projectId,
            ProjectBudgetCreateDto payload);

        Task<Response<IdResponseDto>> UpdateProjectBudgetsAsync(
            Guid id,
            ProjectBudgetUpdateDto payload);

        Task<Response<bool>> DeleteProjectBudgetAsync(Guid id);

        Task<Response<ProjectBudgetSummaryDto>> GetProjectBudgetSummaryAsync(Guid projectId);

        Task<Response<JobSummaryDto>> ExportAsync(
            Guid projectId,
            ReportExportRequestDto payload);

        Task<Response<IdResponseDto>> ImportDefaultAsync(
            Guid projectId,
            BudgetImportDefaultItemRequestDto payload);
    }
}
