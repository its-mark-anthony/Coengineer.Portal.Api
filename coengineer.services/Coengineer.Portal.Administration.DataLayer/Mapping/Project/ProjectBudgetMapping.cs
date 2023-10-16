using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ProjectBudgetMapping
    {
        public static ProjectBudgetDto MapToProjectBudgetDto(ProjectBudget budget)
        {
            budget.Task.TimesheetEntries = budget.Task.TimesheetEntries
                .Where(entry => entry.TimesheetDaily == null || entry.TimesheetDaily.Timesheet == null ||
                    entry.TimesheetDaily.Timesheet.TenantId == budget.Project.TenantId &&
                    entry.TimesheetDaily.Timesheet.CompanyId == budget.Project.CompanyId)
                .ToList();

            return budget == null ? null : new ProjectBudgetDto
            {
                Id = budget.Id,
                Name = budget.Name,
                Code = budget.Code,
                DisplayOrder = budget.DisplayOrder,
                AllowTimeEntry = budget.AllowTimeEntry,
                Type = budget.Type,
                Value = budget.Value,
                Forecast = budget.Forecast,
                CostRate = budget.CostRate,
                SellRate = budget.SellRate,
                ParentBudgetId = budget.ParentBudgetId,
                TaskId = budget.Task?.Id,
                ActualValue = budget.Budgets?.Any() ?? false ? 0M : budget.ActualValue,
                CommittedValue = budget.Budgets?.Any() ?? false ? 0M : budget.CommittedValue,
            };
        }

        public static List<ProjectBudgetDto> MapToProjectBudgetDtoList(IEnumerable<ProjectBudget> budgets)
        {
            if (budgets.IsNullOrEmpty()) return null;

            return budgets
                .Select(budget => MapToProjectBudgetDto(budget))
                .ToList();
        }
    }
}
