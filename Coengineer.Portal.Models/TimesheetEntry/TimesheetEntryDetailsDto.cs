using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntryDetailsDto : TimesheetEntryDto
    {
        public decimal TotalHours {
            get
            {
                var timeDiff = TimeOut - TimeIn;
                var hours = (decimal)timeDiff.Hours;
                var minutes = (decimal)timeDiff.Minutes;
                var seconds = (decimal)timeDiff.Seconds;

                return (hours + (minutes / 60) + (seconds / 3600));
            }
        }

        public TaskSimpleDto Task { get; set; }
    }
}
