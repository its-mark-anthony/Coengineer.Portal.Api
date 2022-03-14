using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Timesheet : DbEntityBase, IEntityUserAuthorized
    {
        public Guid UserId { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public virtual ICollection<TimesheetDaily> TimesheetDailies { get; set; }
    }
}
