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

        Task<Response<List<ProjectBudgetDto>>> SaveBudgetsAsync(
            Guid projectId,
            ProjectBudgetSaveDto update);

        Task<Response<ProjectBudgetDto>> DeleteBudgetAsync(Guid id);
    }
}
