using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimesheetEntry : DbEntityBase
    {
        public Guid TimesheetDailyId { get; set; }

        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public Guid? TaskId { get; set; }

        public BillingType BillingType { get; set; }

        public string Comment { get; set; }

        //[NotMapped]
        //public decimal Hours => NodatimeUtility.GetHoursDuration(TimeIn, TimeOut);

        public virtual TimesheetDaily TimesheetDaily { get; set; }

        [NotMapped]
        public bool IsCompleted =>
            TimesheetDaily?.Timesheet.Status.Equals(ApprovalStatus.Approved) ?? false;

        [NotMapped]
        public bool IsCommitted =>
            TimesheetDaily?.Timesheet.Status.Equals(ApprovalStatus.WaitingForApproval) ?? false;
    }
}
