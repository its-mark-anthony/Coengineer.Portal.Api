using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetUpdateCommand : 
        IDbCommand2<ProjectBudgetUpdateCommandModel, IdResponseDto> { }

    public class ProjectBudgetUpdateCommand : 
        DbCommandBase2<ProjectBudgetUpdateCommandModel, IdResponseDto>, 
        IProjectBudgetUpdateCommand
    {
        private ProjectBudget _budget;

        public ProjectBudgetUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);
            var budgetsToUpdate = new List<ProjectBudget>();
            
            ProjectBudget parentBudget = _cmd.ParentBudgetId.HasValue ?
                context.ProjectBudgets
                .Include(pb => pb.Task)
                .SingleOrDefault(pb => pb.Id == _cmd.ParentBudgetId.Value) :
                null;

            // Update associated task of the budget
            if (_budget.Task != null)
            {
                _budget.Task.Name = _cmd.Name;
                _budget.Task.Code = _budget.Code;
                _budget.Task.AllowTimeEntry = _cmd.AllowTimeEntry;
                _budget.Task.ParentTaskId = parentBudget?.Task.Id;
                _budget.Task.DisplayOrder = _cmd.DisplayOrder;
            }

            _budget.Name = _cmd.Name;
            _budget.Value = _cmd.Value;
            _budget.Forecast = _cmd.Forecast;
            _budget.DisplayOrder = _cmd.DisplayOrder;
            _budget.AllowTimeEntry = _cmd.AllowTimeEntry;
            _budget.ParentBudgetId = _cmd.ParentBudgetId;

            budgetsToUpdate.Add(_budget);

            // Obtain associated children from the budget
            bool shouldUpdateSellRate() => !_cmd.ParentBudgetId.HasValue;
            if (shouldUpdateSellRate())
            {
                var projectBudgets = context.ProjectBudgets
                    .Where(pb => pb.ProjectId == _budget.ProjectId)
                    .ToList();

                var descendants = GetBudgetDescendants(_budget, projectBudgets)
                    ?.Where(targetBudget => targetBudget.Id != _budget.Id);
                budgetsToUpdate.AddRange(descendants);
            }

            // Update sell/cost rate including all the budgets (Labor only)
            if (_cmd.SellRate == 0M && parentBudget.Type == Shared.BudgetType.Labor) _cmd.SellRate = 170M;
            if (_cmd.CostRate == 0M && parentBudget.Type == Shared.BudgetType.Labor) _cmd.CostRate = 110M;

            if (_cmd.SellRate != _budget.SellRate || _cmd.CostRate != _budget.CostRate)
                budgetsToUpdate?.ForEach(decendant => {
                    decendant.SellRate = _cmd.SellRate;
                    decendant.CostRate = _cmd.CostRate;
                });

            await Task.Run(() => context.UpdateRange(budgetsToUpdate));
            _result.Id = _budget.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _budget = context.ProjectBudgets
                .Include(pb => pb.Task)
                .SingleOrDefault(pb => pb.Id == _cmd.BudgetId);

            return _budget != null && _budget.Id != Guid.Empty;
        }

        private List<ProjectBudget> GetBudgetDescendants(ProjectBudget targetBudget, List<ProjectBudget> budgets)
        {
            var associatedBudgets = new List<ProjectBudget>() { targetBudget };

            var budgetChildren = budgets
                .Where(budget => budget.ParentBudgetId.HasValue &&
                    budget.ParentBudgetId.Value == targetBudget.Id);
            budgetChildren?.ToList().ForEach(record =>
            {
                var childBudgets = GetBudgetDescendants(record, budgets);
                associatedBudgets.AddRange(childBudgets);
            });
            return associatedBudgets;
        }
    }

    public class ProjectBudgetUpdateCommandModel
    {
        public Guid BudgetId { get; set; }
        public string Name { get; set; }
        public int DisplayOrder { get; set; }
        public bool AllowTimeEntry { get; set; }
        public decimal Value { get; set; }
        public decimal Forecast { get; set; }
        public decimal CostRate { get; set; }
        public decimal SellRate { get; set; }
        public Guid? ParentBudgetId { get; set; }
    }
}
