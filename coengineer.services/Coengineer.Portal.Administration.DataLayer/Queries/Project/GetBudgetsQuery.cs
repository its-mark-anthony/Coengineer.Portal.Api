using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetBudgetsQuery : DbQueryBase<ProjectBudget, ProjectBudgetCriteriaDto>
    {
        private readonly AdministrationDbContext _context;

        public GetBudgetsQuery(
            AdministrationDbContext context,
            Request<ProjectBudgetCriteriaDto> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<ProjectBudget>> PerformQueryAsync()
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

            return await Task.Run(() => query.AsNoTracking());
        }
    }
}
