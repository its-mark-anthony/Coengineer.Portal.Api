using Coengineer.Portal.Core;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimeoffRange : DbEntityBase, IEntityUserAuthorized
    {
        public Guid UserId { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        [NotMapped]
        public decimal DurationInHours
        {
            get
            {
                return Timeoffs?.Sum(timeoff => timeoff.DurationInHours) ?? 0M;
            }
        }

        public virtual ICollection<Timeoff> Timeoffs { get; set; }
    }
}
