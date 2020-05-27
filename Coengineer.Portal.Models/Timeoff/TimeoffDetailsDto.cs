using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffDetailsDto : TimeoffDto
    {
        public decimal Duration
        { 
            get
            {
                var dateDiff = DateTo - DateFrom;
                var days = (decimal)dateDiff.Days;

                return Range == Shared.DayType.FullDay ?
                    days : Range == Shared.DayType.HalfDay ?
                        days / 2 : 0;
            }
        }

        public int ApprovalSequenceNumber { get; set; }

        public IEnumerable<TimeoffApprovalHistoryDto> TimeoffApprovalHistories { get; set; }
    }
}
