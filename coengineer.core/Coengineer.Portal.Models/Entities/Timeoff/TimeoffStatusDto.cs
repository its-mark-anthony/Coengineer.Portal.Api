using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffStatusDto
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string MonthYear { get; set; }

        public ICollection<TimeoffWeeklyStatusDto> TimeoffWeeklyStatus { get; set; }
    }

    public class TimeoffWeeklyStatusDto : EntityApprovalBaseDto
    {
        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public decimal DurationInHours { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }
    }
}
