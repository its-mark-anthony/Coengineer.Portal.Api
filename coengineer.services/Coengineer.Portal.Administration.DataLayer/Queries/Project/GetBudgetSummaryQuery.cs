using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetBudgetSummaryQuery : DbQueryBase<ProjectBudgetSummary, ProjectBudgetCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetBudgetSummaryQuery(
            AdministrationDbContext context,
            Request<ProjectBudgetCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<ProjectBudgetSummary>> PerformQueryAsync()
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

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    budget => budget.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    budget => budget.ProjectId.Equals(Criteria.ProjectId.Value))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.Name),
                    budget => budget.Name.Equals(Criteria.Name))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.Code),
                    budget => budget.Code.Equals(Criteria.Code))
                .ConditionalWhere(() => Criteria.Type.HasValue,
                    budget => budget.Type.Equals(Criteria.Type.Value));

            var summary = query
                .AsEnumerable()
                .GroupBy(entity => entity.ProjectId)
                .Select(group => new ProjectBudgetSummary()
                {
                    TotalBudgetHours = group.Where(budget => budget.Type.Equals(BudgetType.Labor)).Sum(budget => budget.Value),
                    TotalForecastHours = group.Where(budget => budget.Type.Equals(BudgetType.Labor)).Sum(budget => budget.Forecast),
                    TotalActualHours = group.Where(budget => budget.Type.Equals(BudgetType.Labor)).Sum(budget => budget.ActualValue),
                    TotalBudgetCost = group.Where(budget => budget.Type.Equals(BudgetType.Material)).Sum(budget => budget.Value),
                    TotalForecastCost = group.Where(budget => budget.Type.Equals(BudgetType.Material)).Sum(budget => budget.Forecast),
                    TotalActualCost = group.Where(budget => budget.Type.Equals(BudgetType.Material)).Sum(budget => budget.ActualValue),
                })
                .AsQueryable();

            return await Task.Run(() => summary);
        }
    }
}
