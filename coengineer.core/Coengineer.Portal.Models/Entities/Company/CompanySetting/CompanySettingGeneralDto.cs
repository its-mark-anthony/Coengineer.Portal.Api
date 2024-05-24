using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System;

namespace Coengineer.Portal.Models
{
    public class CompanySettingGeneralDto
    {
        public TimesheetOverdueScheduleType TimesheetOverdueScheduleType { get; set; }
        public TimeHourFormatType TimeHourFormatType { get; set; }
        public IEnumerable<Guid> InvoiceUserIds { get; set; }
        public string CompanyName { get; set; }
        public Guid? CurrencyId { get; set; }
    }
}
