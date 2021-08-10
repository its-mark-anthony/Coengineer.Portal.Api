using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class Timesheet : DbEntityBase, IDbEntityAuthorizeUser
    {
        public Guid UserId { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public virtual ICollection<TimesheetDaily> TimesheetDailies { get; set; }

        [NotMapped]
        public decimal TotalHours
        {
            get
            {
                return (TimesheetDailies == null) ? 0m : TimesheetDailies.Sum(entity => entity.TotalHours);
            }
        }

        [NotMapped]
        public decimal BillableHours
        {
            get
            {
                return (TimesheetDailies == null) ? 0m : TimesheetDailies.Sum(entity => entity.BillableHours);
            }
        }

        [NotMapped]
        public decimal NonBillableHours
        {
            get
            {
                return (TimesheetDailies == null) ? 0m : TimesheetDailies.Sum(entity => entity.NonBillableHours);
            }
        }
    }
}
