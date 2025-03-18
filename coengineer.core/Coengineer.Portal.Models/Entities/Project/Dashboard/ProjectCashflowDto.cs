namespace Coengineer.Portal.Models
{
    public class ProjectCashflowDto
    {
        public decimal IncomeToDate { get; set; }
        public decimal PortfolioValue { get; set; }
        public decimal RemainingIncome => PortfolioValue - IncomeToDate;
        public decimal BudgetCost { get; set; }
        public decimal CostToDate { get; set; }
        public decimal CostRemaining => BudgetCost - CostToDate;
        public decimal Overdue { get; set; }

        public decimal GrossProfit => PortfolioValue - CostToDate;
        public decimal ActualProfit => IncomeToDate - CostToDate;
    }
}
