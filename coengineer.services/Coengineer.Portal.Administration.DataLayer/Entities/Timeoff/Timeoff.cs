using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Timeoff : DbEntityIdBase
    {
       public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public Instant DateEntry { get; set; }

        public string Comment { get; set; }

        public Guid TimeoffRangeId { get; set; }

        [NotMapped]
        public decimal DurationInHours
        {
            get
            {
                return IsTimeOffUncountedHours ? ApiConstants.ZeroHours :
                       Range == DayType.HalfDay ? ApiConstants.HalfDayHours : ApiConstants.FullDayHours;
            }
        }

        public virtual TimeoffRange TimeoffRange { get; set; }

        [NotMapped]
        private bool IsTimeOffUncountedHours
        {
            get { return Type == TimeoffType.TimeOffInLieu; }
        }
    }
}
