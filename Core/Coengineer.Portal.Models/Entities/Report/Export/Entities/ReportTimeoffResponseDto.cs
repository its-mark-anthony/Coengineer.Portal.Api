using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportTimeoffResponseDto
    {
        public string UserEmployeeId { get; set; }

        public string UserFullName { get; set; }

        public string UserEmail { get; set; }

        public string UserMobilePhone { get; set; }

        public TimeoffType? TimeoffType { get; set; }

        public DayType? TimeoffDayRange { get; set; }

        public Instant? TimeoffDateEntry { get; set; }

        public decimal? TimeoffDuration { get; set; }

        public string TimeoffComment { get; set; }
    }
}
