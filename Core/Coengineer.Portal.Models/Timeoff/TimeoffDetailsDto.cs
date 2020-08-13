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
                var hours = days * (Range == DayType.FullDay ?
                        ApiConstants.FullDayHours :
                        Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);

                return hours;
            }
        }

        public string Comment { get; set; }

        public IEnumerable<TimeoffApprovalHistoryDto> TimeoffApprovalHistories { get; set; }
    }
}
