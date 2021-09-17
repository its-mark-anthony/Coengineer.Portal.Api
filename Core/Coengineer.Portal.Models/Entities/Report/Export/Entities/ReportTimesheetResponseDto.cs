using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportTimesheetResponseDto
    {
        public string ProjectName { get; set; }

        public string UserEmployeeId { get; set; }

        public string UserFullName { get; set; }

        public string UserEmail { get; set; }

        public string UserMobilePhone { get; set; }

        public LocalTime? TimesheetTimeIn { get; set; }

        public LocalTime? TimesheetTimeOut { get; set; }

        public Instant? TimesheetDateEntry { get; set; }

        public decimal? TimesheetBillableHours { get; set; }

        public decimal? TimesheetNonBillableHours { get; set; }

        public decimal? TimesheetLeaveHours { get; set; }

        public decimal? TimesheetWorkHours { get; set; }

        public decimal? TimesheetTotalHours { get; set; }

        public string TimesheetTaskName { get; set; }

        public string TimesheetComment { get; set; }
    }
}
