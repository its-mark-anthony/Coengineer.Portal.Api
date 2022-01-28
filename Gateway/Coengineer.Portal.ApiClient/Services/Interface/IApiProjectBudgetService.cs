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

        Task<Response<List<ProjectBudgetDto>>> SaveProjectBudgetsAsync(
            Guid projectId,
            ProjectBudgetSaveDto update);

        Task<Response<ProjectBudgetDto>> DeleteProjectBudgetAsync(Guid id);
    }
}
