namespace Coengineer.Portal.Models
{
    public class ProjectBudgetSummaryDto
    {
        public decimal TotalBudgetHours { get; set; }

        public decimal TotalForecastHours { get; set; }

        public decimal TotalActualHours { get; set; }

        public decimal TotalHours => TotalActualHours + TotalForecastHours;

        public decimal TotalBudgetCost { get; set; }

        public decimal TotalForecastCost { get; set; }

        public decimal TotalActualCost { get; set; }

        public decimal TotalCost => TotalActualCost + TotalForecastCost;
    }
}
