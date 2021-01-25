using System;
using System.Collections.Generic;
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

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public string Comment { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public virtual IEnumerable<TimeoffApprovalHistory> TimeoffApprovalHistories { get; set; }

        [NotMapped]
        public decimal DurationInHours
        {
            get
            {
                var days = NodatimeUtility.GetBusinessDays(DateFrom, DateTo);
                var hours = days * (Range == DayType.FullDay ?
                        ApiConstants.FullDayHours :
                        Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);

                return hours;
            }
        }
    }
}
