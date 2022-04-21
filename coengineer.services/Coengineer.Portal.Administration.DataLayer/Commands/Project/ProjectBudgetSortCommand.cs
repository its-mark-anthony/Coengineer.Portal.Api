using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetSortCommand : IDbCommand2<ProjectBudgetSortCommandModel> { }

    public class ProjectBudgetSortCommand : DbCommandBase2<ProjectBudgetSortCommandModel>, IProjectBudgetSortCommand
    {
        private Project _project;

        public ProjectBudgetSortCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);

            var budgets = context.ProjectBudgets
                .Where(pb => pb.ProjectId == _project.Id)
                .ToList();

            if (budgets.IsNullOrEmpty()) return;

            var treeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetSortStruct>(
                budget => new ProjectBudgetSortStruct(budget.Id, budget.ParentBudgetId, budget.DisplayOrder),
                budget => !budget.ParentBudgetId.HasValue,
                (parent, target) => parent.Id == target.ParentBudgetId,
                (parent, child) => parent.Budgets.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            var budgetsTree = new TreeStructureDirector<ProjectBudget, ProjectBudgetSortStruct>(treeBuilder)
                .TransformTreeNodes(budgets)
                .ToList();

            ResetBudgetDisplayOrder(budgets, budgetsTree);
            await Task.Run(() => context.UpdateRange(budgets));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var budget = context.ProjectBudgets
                .SingleOrDefault(p => p.Id == _cmd.BudgetId);

            _project = context.Projects
                .SingleOrDefault(p => p.Id == budget.ProjectId);

            return _project != null && _project.Id != Guid.Empty;
        }

        private void ResetBudgetDisplayOrder(List<ProjectBudget> budgets, List<ProjectBudgetSortStruct> currentTree)
        {
            var displayIndex = GlobalConstants.DisplayOrderDefaultStart;

            currentTree.ForEach(treeData =>
            {
                var budgetFound = budgets.FirstOrDefault(budget => budget.Id == treeData.BudgetId);
                if (budgetFound == null) return;

                budgetFound.DisplayOrder = displayIndex++;
                if (!treeData.Budgets.IsNullOrEmpty())
                    ResetBudgetDisplayOrder(budgets, treeData.Budgets);
            });
        }

        public struct ProjectBudgetSortStruct
        {
            public Guid BudgetId { get; set; }
            public Guid? ParentBudgetId { get; set; }
            public int DisplayOrder { get; set; }

            public List<ProjectBudgetSortStruct> Budgets;

            public ProjectBudgetSortStruct(Guid budgetId, Guid? parentId, int displayOrder)
            {
                BudgetId = budgetId;
                ParentBudgetId = parentId;
                DisplayOrder = displayOrder;
                Budgets = new List<ProjectBudgetSortStruct>();
            }
        }
    }

    public class ProjectBudgetSortCommandModel
    {
        public Guid BudgetId { get; set; }
    }
}
