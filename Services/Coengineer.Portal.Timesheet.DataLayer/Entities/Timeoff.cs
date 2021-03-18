using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class Timeoff : DbEntityBase, IDbEntityAuthorizeUser
    {
        public Guid UserId { get; set; }

        public ApprovalStatus Status { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public Instant? DateEntry { get; set; }

        public string Comment { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        [NotMapped]
        public decimal DurationInHours
        {
            get
            {
                return Range == DayType.HalfDay ? ApiConstants.HalfDayHours : ApiConstants.FullDayHours;
            }
        }

        // TODO: REMOVE THIS
        public Instant DateFrom { get { return DateEntry ?? new Instant(); } set { } }

        public Instant DateTo { get { return DateEntry ?? new Instant(); } set { } }
    }
}
