using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectBudgetQuery : DbQueryBase<ProjectBudget, ProjectBudgetCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetProjectBudgetQuery(
            ProjectDbContext context,
            Request<ProjectBudgetCriteria> request) : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<ProjectBudget>> PerformQueryAsync()
        {
            var query = _context.ProjectBudget
                .Include(budgetEntries => budgetEntries.BudgetEntries)
                .ThenInclude(forecast => forecast.BudgetEntryForecast)
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    budget => budget.ProjectId.Equals(Criteria.ProjectId.Value))
                .ConditionalWhere(() => Criteria.ProjectBudgetId.HasValue,
                    budget => budget.Id.Equals(Criteria.ProjectBudgetId.Value))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrEmpty(Criteria.Name),
                    (Criteria.Name, budget => budget.Name))
                .IncludeOrderByCollection(
                        new OrderByCollection<ProjectBudget>(
                            SortOrder.Ascending,
                            budget => budget.Name));

            return await System.Threading.Tasks.Task.Run(() => query);
        }
    }
}
