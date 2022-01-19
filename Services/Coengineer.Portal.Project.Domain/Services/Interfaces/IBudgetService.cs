using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Project.Domain
{
    public interface IBudgetService : IEntityServiceBase
    {
        Task<Response<List<ProjectBudgetDto>>> GetProjectBudget(
            Guid id, Request<ProjectBudgetCriteria> request);

        Task<Response<ProjectBudgetDto>> GetProjectBudget(
           Guid id, Guid projectBudgetId);

        Task<Response<ProjectBudgetDto>> CreateProjectBudgetAsync(Guid id,
            ProjectBudgetCreateDto createPayload);

        Task<Response<ProjectBudgetDto>> UpdateProjectBudgetAsync(Guid id,
            Guid projectBudgetId,
            ProjectBudgetUpdateDto updatePayload);

        Task<Response<ProjectBudgetDto>> DeleteProjectBudgetAsync(Guid id,
            Guid projectBudgetId);

        Task<Response<List<BudgetEntryDto>>> DeleteBudgetEntriesByBudgetId(
            Guid projectBudgetId);
    }
}
