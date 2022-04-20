using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSummaryCriteriaDto 
    {
        public Instant? Date { get; set; }

        public bool ShowAllUsers { get; set; }
    }
}
