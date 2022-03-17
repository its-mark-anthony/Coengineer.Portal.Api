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
            ProjectBudgetCriteria request);

        Task<Response<ProjectBudgetDto>> CreateProjectBudgetsAsync(
            Guid projectId,
            ProjectBudgetCreateDto payload);

        Task<Response<ProjectBudgetDto>> UpdateProjectBudgetsAsync(
            Guid id,
            ProjectBudgetUpdateDto payload);

        Task<Response<ProjectBudgetDto>> DeleteProjectBudgetAsync(Guid id);

        Task<Response<List<ProjectBudgetSummaryDto>>> GetProjectBudgetSummariesAsync(
            Guid projectId,
            ProjectBudgetCriteria criteria);
    }
}
