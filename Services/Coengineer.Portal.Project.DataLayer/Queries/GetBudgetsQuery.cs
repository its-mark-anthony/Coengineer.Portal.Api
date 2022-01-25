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
                .ConditionalInclude(() => Criteria.Id.HasValue,
                    budget => budget.Id.Equals(Criteria.Id.Value) ||
                        budget.ParentBudgetId.Equals(Criteria.Id.Value))
                .ConditionalInclude(() => !string.IsNullOrWhiteSpace(Criteria.Name),
                    budget => budget.Name.Equals(Criteria.Name))
                .ConditionalInclude(() => !string.IsNullOrWhiteSpace(Criteria.Code),
                    budget => budget.Code.Equals(Criteria.Code))
                
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    budget => budget.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    budget => budget.ProjectId.Equals(Criteria.ProjectId.Value));

            return await System.Threading.Tasks.Task
                .Run(() => query.AsNoTracking());
        }
    }
}
