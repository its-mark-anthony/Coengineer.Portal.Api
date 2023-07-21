using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IBudgetService : IEntityServiceBase
    {
        Task<Response<List<ProjectBudgetDto>>> GetBudgetsAsync(
            ProjectBudgetCriteriaDto criteria);

        Task<Response<IdResponseDto>> CreateBudgetAsync(
            Guid projectId, 
            ProjectBudgetCreateDto create);

        Task<Response<IdResponseDto>> UpdateBudgetAsync(
            Guid budgetId,
            ProjectBudgetUpdateDto update);

        Task<Response<bool>> DeleteBudgetAsync(Guid budgetId);

        Task<Response<ProjectBudgetSummaryDto>> GetBudgetSummaryAsync(Guid budgetId);

        Task<Response<IdsResponseDto>> CloneBudgetsByProjectIdAsync(
            Guid cloneProjectId,
            Guid newProjectId);

        Task<Response<IdResponseDto>> ImportDefaultAsync(
            Guid projectId,
            BudgetImportDefaultItemRequestDto payload);

        Task<Response<JobSummaryDto>> ExportAsync(
            Guid projectId,
            ReportExportRequestDto payload);
    }
}
