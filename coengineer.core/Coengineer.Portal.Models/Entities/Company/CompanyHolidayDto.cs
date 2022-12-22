using NodaTime;

namespace Coengineer.Portal.Models
{
    public class CompanyHolidayDto : EntityBaseDto
    {
        public Instant Date { get; set; }
        public string Description { get; set; }
    }
}
