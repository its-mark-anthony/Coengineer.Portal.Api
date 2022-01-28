using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project
{
    public interface IBudgetService : IEntityServiceBase
    {
        Task<Response<List<ProjectBudgetDto>>> GetBudgetsAsync(
            Request<ProjectBudgetCriteria> request);

        Task<Response<ProjectBudgetDto>> CreateBudgetAsync(
            Guid projectId, 
            ProjectBudgetCreateDto create);

        Task<Response<ProjectBudgetDto>> UpdateBudgetAsync(
            Guid projectId, 
            Guid budgetId,
            ProjectBudgetUpdateDto update);

        Task<Response<ProjectBudgetDto>> DeleteBudgetAsync(Guid id);
    }
}
