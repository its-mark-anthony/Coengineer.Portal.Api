using Coengineer.Portal.Core;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimeoffRange : DbEntityBase, IDbEntityAuthorizeUser
    {
        public Guid UserId { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public virtual ICollection<Timeoff> Timeoffs { get; set; }
    }
}
