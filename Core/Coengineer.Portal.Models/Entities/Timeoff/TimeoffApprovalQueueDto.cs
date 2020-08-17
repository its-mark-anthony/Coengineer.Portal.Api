using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffApprovalQueueDto : TimeoffDto
    {
        public string UserFullName { get; set; }

        public PendingApproverType PendingApprover { get; set; } = PendingApproverType.None;

        public int ApprovalSequenceNumber { get; set; }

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
    }
}
