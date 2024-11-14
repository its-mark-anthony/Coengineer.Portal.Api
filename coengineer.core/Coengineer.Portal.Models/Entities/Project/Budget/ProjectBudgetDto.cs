using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public int DisplayOrder { get; set; }

        public bool AllowTimeEntry { get; set; }

        public BudgetType Type { get; set; }

        public decimal Value { get; set; } // Budget Hours (Labor only)

        public decimal Forecast { get; set; } // Forecast Hours and Forecast Cost

        public decimal CostRate { get; set; }

        public decimal SellRate { get; set; }

        public Guid? ParentBudgetId { get; set; }

        public Guid? TaskId { get; set; }

        public decimal ActualValue { get; set; }

        public ICollection<ProjectBudgetDto> Budgets { get; set; } = new List<ProjectBudgetDto>();

        public bool IsParent => Budgets.Any();

        public decimal Variants =>
            Type == BudgetType.Material ? TotalCost - (TotalActual + TotalCommitted) :
            Type == BudgetType.Labor ? TotalValue - (TotalActual + TotalForeCast) : 0M;

        public decimal Cost =>
            Type == BudgetType.Labor ? Value * CostRate :
            Type == BudgetType.Material ? CostRate : 0M; // Budget Cost

        public decimal Sell =>
            Type == BudgetType.Labor ? Value * SellRate :
            Type == BudgetType.Material ? SellRate : 0M; // Budget Sell

        public decimal CommittedValue { get; set; } // Committed Cost and Committed Hours (Waiting for Approval ones)

        /* Calculations */
        // Labor: Budget Hours
        public decimal TotalValue => (IsParent ? 0M : Value) + Budgets?.Sum(budget => budget.TotalValue) ?? 0M; // Total: Budget Hours

        // Material: Budget Cost
        // Labor: Budget Cost
        public decimal TotalCost => (IsParent ? 0M : Cost) + Budgets?.Sum(budget => budget.TotalCost) ?? 0M; // Total: Budget Cost

        // Material: Budget Sell
        // Labor: Budget Sell
        public decimal TotalSell => (IsParent ? 0M : Sell) + Budgets?.Sum(budget => budget.TotalSell) ?? 0M; // Total: Budget Sell

        // Material: Actual Cost
        // Labor: Actual Hours
        public decimal TotalActual => ActualValue + Budgets?.Sum(budget => budget.TotalActual) ?? 0M; // Total: Actual Hours and Actual Cost

        // Material: Committed Cost
        public decimal TotalCommitted => CommittedValue + Budgets?.Sum(budget => budget.TotalCommitted) ?? 0M; // Total: Committed Hours and Committed Cost

        public decimal TotalForeCast => (IsParent ? 0M : Forecast) + Budgets?.Sum(budget => budget.TotalForeCast) ?? 0M; // Total: Forecast

        // Labor: Forecast Hours
        public decimal CalculatedForecast => (IsParent ? Budgets?.Sum(budget => budget.CalculatedForecast) ?? 0M : ActualValue + Forecast); // Forecast Hours and Forecast Cost with calculation of (Commited + Actual)

        // Labor: Actual Cost
        public decimal TotalCostToDate => IsParent ? Budgets?.Sum(budget => budget.TotalCostToDate) ?? 0M : CostRate * ActualValue;

        // Labor: Actual Sell
        public decimal TotalSellToDate => IsParent ? Budgets?.Sum(budget => budget.TotalSellToDate) ?? 0M : SellRate * ActualValue;

        // Material: Cost to Complete
        // Labor: Hours to Complete
        // TODO: the formula for this should be Budget Cost - Actual Cost
        // Check this Project Material Budget TT-22040
        public decimal TotalValueToComplete => IsParent ? Budgets?.Sum(budget => budget.TotalValueToComplete) ?? 0M : Value - ActualValue;

        public int GrossProfitPercentage => (TotalSellToDate != 0M) ? (int)(TotalCostToDate / TotalSellToDate * 100) : 0;
    }
}