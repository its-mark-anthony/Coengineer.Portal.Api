using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class TimesheetOverdueSummaryDto
    {
        public Guid UserId { get; set; }

        public IEnumerable<TimesheetOverdueDto> UnsubmittedTimesheets { get; set; }

        public IEnumerable<Instant> TimesheetsDateFrom { get; set; }
    }

    public class TimesheetOverdueDto
    {
        public Guid Id { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public decimal BillableHours => TimesheetDailies?
            .Sum(daily => daily.TimesheetEntries?.Where(entry => entry.BillingType == BillingType.Billable)
                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))) ?? 0M;

        public decimal NonBillableHours => TimesheetDailies?
            .Sum(daily => daily.TimesheetEntries?.Where(entry => entry.BillingType == BillingType.NonBillable)
                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))) ?? 0M;

        public IEnumerable<TimesheetDailyDto> TimesheetDailies { get; set; }

        public decimal TimeoffHours { get; set; }

        public decimal WorkHours => BillableHours + NonBillableHours;

        public decimal TotalHours => WorkHours + TimeoffHours;
    }
}
