using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetBudgetsQuery : DbQueryBase<Budget, ProjectBudgetCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetBudgetsQuery(
            ProjectDbContext context,
            Request<ProjectBudgetCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Budget>> PerformQueryAsync()
        {
            var query = _context.Budgets
                .Include(budget => budget.ParentBudget)
                .Include(budget => budget.Task)
                    .ThenInclude(task => task.ParentTask)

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

            return await System.Threading.Tasks.Task
                .Run(() => query.AsNoTracking());
        }
    }
}
