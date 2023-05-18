using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityApprovalBaseDto, IAuditableCreate
    {
        public Guid UserId { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public decimal BillableHours => TimesheetDailies?
            .Sum(daily => daily.TimesheetEntries?.Where(entry => entry.BillingType == BillingType.Billable)
                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))) ?? 0M;

        public decimal NonBillableHours => TimesheetDailies?
            .Sum(daily => daily.TimesheetEntries?.Where(entry => entry.BillingType == BillingType.NonBillable)
                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))) ?? 0M;

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public IEnumerable<TimesheetDailyDto> TimesheetDailies { get; set; }

        [NotMapped]
        public IEnumerable<TimeoffRangeDto> TimeoffRangeDto { get; set; }

        public decimal TimeoffHours => TimeoffRangeDto?
            .Sum(range => range.Timeoffs?
                .Sum(timeoff => timeoff.DurationInHours)) ?? 0M;

        public decimal WorkHours => BillableHours + NonBillableHours;

        public decimal TotalHours => WorkHours + TimeoffHours;
    }
}
