using System;
using System.Collections.Generic;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class CompanySettingGeneralPatchDto : IPatchable
    {
        public TimesheetOverdueScheduleType? TimesheetOverdueScheduleType { get; set; }

        public TimeHourFormatType? TimeHourFormatType { get; set; }

        public IEnumerable<Guid> InvoiceUserIds { get; set; }

        public string CompanyName { get; set; }

        public Guid? CurrencyId { get; set; }
    }
}
