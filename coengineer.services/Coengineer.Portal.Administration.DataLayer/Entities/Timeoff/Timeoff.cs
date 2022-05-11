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
                return Range == DayType.HalfDay ? ApiConstants.HalfDayHours : ApiConstants.FullDayHours;
            }
        }

        public string Reference { get; set; }

        public virtual TimeoffRange TimeoffRange { get; set; }
    }
}
