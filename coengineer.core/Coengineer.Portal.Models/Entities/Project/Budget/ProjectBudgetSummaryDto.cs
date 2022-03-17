namespace Coengineer.Portal.Models
{
    public class ProjectBudgetSummaryDto
    {
        public decimal LaborBudget { get; set; }

        public decimal LaborForecast { get; set; }

        public decimal LaborActual { get; set; }

        public decimal LaborTotal => LaborActual + LaborForecast;

        public decimal MaterialBudget { get; set; }

        public decimal MaterialForecast { get; set; }

        public decimal MaterialActual { get; set; }

        public decimal MaterialTotal => MaterialActual + MaterialForecast;
    }
}
