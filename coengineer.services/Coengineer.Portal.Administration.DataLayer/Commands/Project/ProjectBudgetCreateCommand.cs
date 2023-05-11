using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetCreateCommand : 
        IDbCommand2<ProjectBudgetCreateCommandModel, IdResponseDto> { }

    public class ProjectBudgetCreateCommand : 
        DbCommandBase2<ProjectBudgetCreateCommandModel, IdResponseDto>, 
        IProjectBudgetCreateCommand
    {
        private Project _project;
        private ProjectBudget _createEntityRef;

        public ProjectBudgetCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ProjectBudget()
            {
                ProjectId = _cmd.ProjectId,
                Name = _cmd.Name,
                Code = GenerateBudgetCode(),
                Type = _cmd.Type,
                DisplayOrder = _cmd.ParentBudgetId.HasValue ?
                    _cmd.DisplayOrder : 
                    (_project.Tasks.Count + 1),
                AllowTimeEntry = _cmd.AllowTimeEntry,
                Value = _cmd.Value, // This is the budget value
                Forecast = _cmd.Forecast,
                CostRate = _cmd.Type == BudgetType.Labor ? _cmd.CostRate == 0M ? 110M : _cmd.CostRate : _cmd.CostRate,
                SellRate = _cmd.Type == BudgetType.Labor ? _cmd.SellRate == 0M ? 170M : _cmd.SellRate : _cmd.SellRate,
                ParentBudgetId = _cmd.ParentBudgetId,
                Task = new ProjectTask()
                {
                    Name = _cmd.Name,
                    Code = GenerateBudgetCode(),
                    ProjectId = _cmd.ProjectId,
                    DisplayOrder = _cmd.DisplayOrder,
                    AllowTimeEntry = _cmd.AllowTimeEntry
                }
            };

            // Update the associated sell rate when the provided 
            // budget is not a main parent.
            var context = (DbContext as AdministrationDbContext);
            ProjectBudget parentBudget = _cmd.ParentBudgetId.HasValue ?
                context.ProjectBudgets
                .Include(pb => pb.Task)
                .SingleOrDefault(pb => pb.Id == _cmd.ParentBudgetId.Value) :
                null;
            if (parentBudget != null)
            {
                _createEntityRef.Task.ParentTaskId = parentBudget.Task.Id;
                //_createEntityRef.SellRate = parentBudget.SellRate;
            }

            await context.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _project = context.Projects
                .Include(p => p.Tasks)
                .SingleOrDefault(p => p.Id == _cmd.ProjectId);

            return _project != null &&
                !string.IsNullOrWhiteSpace(_cmd.Name);
        }

        private string GenerateBudgetCode()
        {
            var maximumCodeGenerated = (!_project.Tasks.IsNullOrEmpty()) ? _project.Tasks
                .Select(task =>
                {
                    var splittedCode = task.Code?.Split("-");
                    return splittedCode?.Length > 1 ?
                        int.Parse(splittedCode[splittedCode.Length - 1]) :
                        _project.Tasks.Count;
                }).Max() : 0;
            var nextTargetNo = maximumCodeGenerated + 1;
            var sequenceCode = nextTargetNo.ToString("D3");

            var projectCode = !string.IsNullOrWhiteSpace(_project.Code) ?
                    _project.Code :
                    _project.Name?.Split("-")[0].Trim();
            return $"{projectCode}-{sequenceCode}";
        }
    }

    public class ProjectBudgetCreateCommandModel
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
    }
}
