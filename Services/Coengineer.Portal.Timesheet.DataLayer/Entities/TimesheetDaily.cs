using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDaily : DbEntityBase
    {
        public Guid TimesheetId { get; set; }

        public Instant DateEntry { get; set; }

        public virtual ICollection<TimesheetEntry> TimesheetEntries { get; set; }

        [NotMapped]
        public decimal TotalHours
        {
            get
            {
                return (TimesheetEntries == null) ? 0m : TimesheetEntries.Sum(entity => entity.TotalHours);
            }
        }

        [NotMapped]
        public decimal BillableHours
        {
            get
            {
                return (TimesheetEntries == null) ? 0m : TimesheetEntries.Sum(entity => entity.BillableHours);
            }
        }

        [NotMapped]
        public decimal NonBillableHours
        {
            get
            {
                return (TimesheetEntries == null) ? 0m : TimesheetEntries.Sum(entity => entity.NonBillableHours);
            }
        }
    }
}
