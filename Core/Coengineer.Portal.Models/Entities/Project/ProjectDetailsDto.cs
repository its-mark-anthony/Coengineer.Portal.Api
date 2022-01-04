using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public decimal? TotalContractValue { get; set; }

        public CompanyDto Company { get; set; }

        public ProjectManagerDetailsDto ProjectManager { get; set; }

        public UserDto User { get; set; }

        public ICollection<ProjectDurationMonthDto> ProjectDurationMonths { get; set; }

        public ICollection<ProjectBudgetDto> Budgets { get; set; }

        public decimal TotalLaborBudgetHours
        {
            get
            {
                var totalHours = 0M;
                if (Budgets != null && Budgets.Any())
                {
                    foreach (var entry in Budgets)
                    {
                        if (entry.BudgetType == BudgetType.Labor)
                        {
                            totalHours += entry.BudgetHours;
                        }
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }

        public decimal TotalMaterialBudgetCost
        {
            get
            {
                var totalHours = 0M;
                if (Budgets != null && Budgets.Any())
                {
                    foreach (var entry in Budgets)
                    {
                        if (entry.BudgetType == BudgetType.Material)
                        {
                            totalHours += entry.BudgetCost;
                        }
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }

        public decimal TotalForecastHoursToComplete
        {
            get
            {
                return TotalLaborForecastValue - TotalLaborActualValue;
            }
        }

        public decimal TotalLaborForecastValue
        {
            get
            {
                var totalHours = 0M;
                if (Budgets != null && Budgets.Any())
                {
                    foreach (var entry in Budgets)
                    {
                        if (entry.BudgetType == BudgetType.Labor)
                        {
                            totalHours += entry.TotalEntryForecastValue;
                        }
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }

        public decimal TotalLaborActualValue
        {
            get
            {
                var totalHours = 0M;
                if (Budgets != null && Budgets.Any())
                {
                    foreach (var entry in Budgets)
                    {
                        if (entry.BudgetType == BudgetType.Labor)
                        {
                            totalHours += entry.TotalEntryActualValue;
                        }
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }

        public decimal TotalMaterialForecastValue
        {
            get
            {
                var totalHours = 0M;
                if (Budgets != null && Budgets.Any())
                {
                    foreach (var entry in Budgets)
                    {
                        if (entry.BudgetType == BudgetType.Material)
                        {
                            totalHours += entry.TotalEntryForecastValue;
                        }
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }

        public decimal TotalMaterialActualValue
        {
            get
            {
                var totalHours = 0M;
                if (Budgets != null && Budgets.Any())
                {
                    foreach (var entry in Budgets)
                    {
                        if (entry.BudgetType == BudgetType.Material)
                        {
                            totalHours += entry.TotalEntryActualValue;
                        }
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }
    }
}