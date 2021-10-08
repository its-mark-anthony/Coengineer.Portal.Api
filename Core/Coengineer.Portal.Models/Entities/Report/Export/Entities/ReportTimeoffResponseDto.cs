using System.ComponentModel;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportTimeoffResponseDto
    {
        [DisplayName("User Employee Id")]
        public string UserEmployeeId { get; set; }

        [DisplayName("User Full Name")]
        public string UserFullName { get; set; }

        [DisplayName("User Email")]
        public string UserEmail { get; set; }

        [DisplayName("User Mobile")]
        public string UserMobilePhone { get; set; }

        [DisplayName("Type")]
        public TimeoffType? TimeoffType { get; set; }

        [DisplayName("Range")]
        public DayType? TimeoffDayRange { get; set; }

        [DisplayName("Date Entry")]
        public Instant? TimeoffDateEntry { get; set; }

        [DisplayName("Duration")]
        public decimal? TimeoffDuration { get; set; }

        [DisplayName("Comment")]
        public string TimeoffComment { get; set; }
    }
}
