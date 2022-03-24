using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetSummaryQuery :
        IDbQuery2<ProjectBudgetSummaryDto, BaseCriteria>
    { }

    public class ProjectBudgetSummaryQuery :
        DbQueryBase2<ProjectBudgetSummaryDto, BaseCriteria>,
        IProjectBudgetSummaryQuery
    {
        public ProjectBudgetSummaryQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProjectBudgetSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.ProjectBudgets
                .Include(budget => budget.ParentBudget)
                .Include(budget => budget.Task)
                    .ThenInclude(task => task.ParentTask)
                .Include(budget => budget.Task)
                    .ThenInclude(task => task.TimesheetEntries)
                .Include(budget => budget.ProcurementItems)
                    .ThenInclude(lineItems => lineItems.Procurement)
                        .ThenInclude(lineItems => lineItems.ApprovalHistories)

                .ConditionalWhere(() => _criteria.Id != Guid.Empty,
                    budget => budget.ProjectId == _criteria.Id);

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
                });

            return summary.AsQueryable();
        }
    }
}
