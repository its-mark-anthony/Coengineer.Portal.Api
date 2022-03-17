using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetBudgetSummaryQuery : DbQueryBase<ProjectBudgetSummaryDto>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _projectId;

        public GetBudgetSummaryQuery(
            AdministrationDbContext context,
            Guid projectId)
            : base(context.UserContext)
        {
            _context = context;
            _projectId = projectId;
        }

        protected override async Task<IQueryable<ProjectBudgetSummaryDto>> PerformQueryAsync()
        {
            var query = _context.ProjectBudgets
                .Include(budget => budget.ParentBudget)
                .Include(budget => budget.Task)
                    .ThenInclude(task => task.ParentTask)
                .Include(budget => budget.Task)
                    .ThenInclude(task => task.TimesheetEntries)
                .Include(budget => budget.ProcurementItems)
                    .ThenInclude(lineItems => lineItems.Procurement)
                        .ThenInclude(lineItems => lineItems.ApprovalHistories)

                .ConditionalWhere(() => _projectId != Guid.Empty,
                    budget => budget.ProjectId.Equals(_projectId));

            var summary = query
                .AsEnumerable()
                .GroupBy(entity => entity.ProjectId)
                .Select(group => new ProjectBudgetSummaryDto()
                {
                    LaborBudget = group
                        .Where(budget => budget.Type.Equals(BudgetType.Labor) && !budget.ParentBudgetId.HasValue)
                        .Sum(budget => budget.Value),
                    LaborForecast = group
                        .Where(budget => budget.Type.Equals(BudgetType.Labor) && !budget.ParentBudgetId.HasValue)
                        .Sum(budget => budget.Forecast),
                    LaborActual = group
                        .Where(budget => budget.Type.Equals(BudgetType.Labor))
                        .Sum(budget => budget.ActualValue),

                    MaterialBudget = group
                        .Where(budget => budget.Type.Equals(BudgetType.Material) && !budget.ParentBudgetId.HasValue)
                        .Sum(budget => budget.Value),
                    MaterialForecast = group
                        .Where(budget => budget.Type.Equals(BudgetType.Material) && !budget.ParentBudgetId.HasValue)
                        .Sum(budget => budget.Forecast),
                    MaterialActual = group
                        .Where(budget => budget.Type.Equals(BudgetType.Material))
                        .Sum(budget => budget.ActualValue)
                })
                .AsQueryable();

            return await Task.Run(() => summary);
        }
    }
}
