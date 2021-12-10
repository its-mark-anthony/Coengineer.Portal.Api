using System.ComponentModel;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportTimesheetResponseDto
    {
        [DisplayName("Project")]
        public string ProjectName { get; set; }

        [DisplayName("User Employee Id")]
        public string UserEmployeeId { get; set; }

        [DisplayName("User Full Name")]
        public string UserFullName { get; set; }

        [DisplayName("User Email")]
        public string UserEmail { get; set; }

        [DisplayName("User Mobile")]
        public string UserMobilePhone { get; set; }

        [DisplayName("Time In")]
        public LocalTime? TimesheetTimeIn { get; set; }

        [DisplayName("Time Out")]
        public LocalTime? TimesheetTimeOut { get; set; }

        [DisplayName("Date Entry")]
        public Instant? TimesheetDateEntry { get; set; }

        [DisplayName("Billable Hours")]
        public decimal? TimesheetBillableHours { get; set; }

        [DisplayName("Non-Billable Hours")]
        public decimal? TimesheetNonBillableHours { get; set; }

        [DisplayName("Leave Hours")]
        public decimal? TimesheetLeaveHours { get; set; }

        [DisplayName("Work Hours")]
        public decimal? TimesheetWorkHours { get; set; }

        [DisplayName("Total Hours")]
        public decimal? TimesheetTotalHours { get; set; }

        [DisplayName("Utilisation")]
        public decimal? TimesheetUtilisation { get; set; }

        [DisplayName("Standard Work Hours")]
        public decimal? TimesheetStandardWorkHours { get; set; }

        [DisplayName("Task")]
        public string TimesheetTaskName { get; set; }

        [DisplayName("Comment")]
        public string TimesheetComment { get; set; }
    }
}
