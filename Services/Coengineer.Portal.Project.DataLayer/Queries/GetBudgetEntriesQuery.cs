using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetBudgetEntriesQuery : DbQueryBase<BudgetEntry, BudgetEntryCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetBudgetEntriesQuery(
            ProjectDbContext context,
            Request<BudgetEntryCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<BudgetEntry>> PerformQueryAsync()
        {
            var budgetEntries = _context.BudgetEntries
                .Include(forecast => forecast.BudgetEntryForecast)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    budgetEntries => budgetEntries.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectBudgetId.HasValue,
                    budgetEntries => budgetEntries.BudgetId.Equals(Criteria.ProjectBudgetId.Value))
                .AsNoTracking();

            return await System.Threading.Tasks.Task.Run(() => budgetEntries);
        }
    }
}
