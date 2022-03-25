using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetDeleteCommand : IDbCommand2<ProjectBudgetDeleteCommandModel> { }

    public class ProjectBudgetDeleteCommand : DbCommandBase2<ProjectBudgetDeleteCommandModel>, IProjectBudgetDeleteCommand
    {
        private ProjectBudget _budget;

        public ProjectBudgetDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);
            await Task.Run(() => context.ProjectBudgets.Remove(_budget));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _budget = context.ProjectBudgets
                .Include(pb => pb.Task)
                .SingleOrDefault(pb => pb.Id == _cmd.BudgetId);

            return _budget != null && _budget.Id != Guid.Empty;
        }
    }

    public class ProjectBudgetDeleteCommandModel
    {
        public Guid BudgetId { get; set; }
    }
}
