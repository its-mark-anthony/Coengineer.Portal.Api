using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffDetailsDto : TimeoffDto
    {
        public decimal Duration
        { 
            get
            {
                var days = NodatimeUtility.GetBusinessDays(DateFrom, DateTo);
                var hours = days * (Range == DayType.FullDay ? 8 : Range == DayType.HalfDay ? 4 : 0);

                return hours;
            }
        }

        public int ApprovalSequenceNumber { get; set; }

        public IEnumerable<TimeoffApprovalHistoryDto> TimeoffApprovalHistories { get; set; }
    }
}
