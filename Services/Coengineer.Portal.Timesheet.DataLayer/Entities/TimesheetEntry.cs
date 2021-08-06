using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetEntry : DbEntityBase
    {
        public Guid TimesheetDailyId { get; set; }

        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public Guid TaskId { get; set; }

        public TimeExpense TimeExpense { get; set; }

        public string Comment { get; set; }

        [NotMapped]
        public decimal TotalHours
        {
            get
            {
                return NodatimeUtility.GetHoursDuration(TimeIn, TimeOut);
            }
        }

        [NotMapped]
        public decimal BillableHours
        {
            get
            {
                return TimeExpense == TimeExpense.Billable ? NodatimeUtility.GetHoursDuration(TimeIn, TimeOut) : 0;
            }
        }

        [NotMapped]
        public decimal NonBillableHours
        {
            get
            {
                return TimeExpense == TimeExpense.NonBillable ? NodatimeUtility.GetHoursDuration(TimeIn, TimeOut) : 0;
            }
        }
    }
}
