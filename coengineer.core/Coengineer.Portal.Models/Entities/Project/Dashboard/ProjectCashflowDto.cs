namespace Coengineer.Portal.Models
{
    public class ProjectCashflowDto
    {
        public decimal Overdue { get; set; }
        public decimal IncomeToDate { get; set; }
        public decimal RemainingIncome { get; set; }
        public decimal CostToDate { get; set; }
        public decimal CostRemaining { get; set; }
        public decimal PortfolioValue { get; set; }
    }
}
