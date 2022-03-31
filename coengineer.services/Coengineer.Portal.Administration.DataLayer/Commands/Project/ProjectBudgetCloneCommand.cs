using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetCloneCommand : 
        IDbCommand2<ProjectBudgetCloneSummaryCommandModel, IdsResponseDto> { }

    public class ProjectBudgetCloneCommand :
        DbCommandBase2<ProjectBudgetCloneSummaryCommandModel, IdsResponseDto>,
        IProjectBudgetCloneCommand
    {
        private int _sequenceNo { get; set; }
        private Project _project;
        private List<ProjectBudget> _createEntityRefs;

        public ProjectBudgetCloneCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { _createEntityRefs = new List<ProjectBudget>(); }

        protected override async Task BuildCommandAsync()
        {
            var displayOrder = 0;
            var context = (DbContext as AdministrationDbContext);
            foreach (var model in _cmd.Budgets)
            {
                displayOrder++;
                var budgetCode = GenerateBudgetCode();
                var entity = new ProjectBudget()
                {
                    ProjectId = _cmd.ProjectId,
                    Name = model.Name,
                    Code = budgetCode,
                    Type = model.Type,
                    DisplayOrder = displayOrder,
                    AllowTimeEntry = model.AllowTimeEntry,
                    Value = model.Value,
                    Forecast = model.Forecast,
                    CostRate = model.CostRate,
                    SellRate = model.SellRate,
                    ParentBudgetId = null,
                    Task = new ProjectTask()
                    {
                        Name = model.Name,
                        Code = budgetCode,
                        ProjectId = _cmd.ProjectId,
                        DisplayOrder = displayOrder,
                        AllowTimeEntry = model.AllowTimeEntry
                    },
                    Budgets = DescendentsBudgetCreate(model.Budgets)
                };

                _createEntityRefs.Add(entity);
            }
            await context.AddRangeAsync(_createEntityRefs);

            _result.Ids = _createEntityRefs.Select(entity => entity.Id).ToList();
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _project = context.Projects
                .Include(p => p.Tasks)
                .SingleOrDefault(p => p.Id == _cmd.ProjectId);

            return _project != null;
        }

        private string GenerateBudgetCode()
        {
            var sequenceCode = (++_sequenceNo).ToString("D3");
            var projectCode = !string.IsNullOrWhiteSpace(_project.Code) ?
                    _project.Code :
                    _project.Name?.Split("-")[0].Trim();
            return $"{projectCode}-{sequenceCode}";
        }

        private ICollection<ProjectBudget> DescendentsBudgetCreate(IEnumerable<ProjectBudgetCloneCommandModel> budgets)
        {
            if (budgets.IsNullOrEmpty()) { return null; }

            var displayOrder = 0;
            var entityReferences = new List<ProjectBudget>();
            foreach (var model in budgets)
            { 
                displayOrder++;
                var budgetCode = GenerateBudgetCode();
                var entity = new ProjectBudget()
                {
                    ProjectId = _cmd.ProjectId,
                    Name = model.Name,
                    Code = budgetCode,
                    Type = model.Type,
                    DisplayOrder = displayOrder,
                    AllowTimeEntry = model.AllowTimeEntry,
                    Value = model.Value,
                    Forecast = model.Forecast,
                    CostRate = model.CostRate,
                    SellRate = model.SellRate,
                    ParentBudgetId = Guid.Empty,
                    Task = new ProjectTask()
                    {
                        Name = model.Name,
                        Code = budgetCode,
                        ProjectId = _cmd.ProjectId,
                        DisplayOrder = displayOrder,
                        AllowTimeEntry = model.AllowTimeEntry
                    },
                    Budgets = DescendentsBudgetCreate(model.Budgets)
                };

                entityReferences.Add(entity);
            }

            return entityReferences;
        }
    }

    public class ProjectBudgetCloneSummaryCommandModel
    {
        public Guid ProjectId { get; set; }

        public ICollection<ProjectBudgetCloneCommandModel> Budgets { get; set; }
    }

    public class ProjectBudgetCloneCommandModel
    {
        public string Name { get; set; }
        public BudgetType Type { get; set; }
        public int DisplayOrder { get; set; }
        public bool AllowTimeEntry { get; set; }
        public decimal Value { get; set; }
        public decimal Forecast { get; set; }
        public decimal CostRate { get; set; }
        public decimal SellRate { get; set; }

        public Guid ProjectId { get; set; }
        public Guid? ParentBudgetId { get; set; }
        public IEnumerable<ProjectBudgetCloneCommandModel> Budgets { get; set; }
    }

}
