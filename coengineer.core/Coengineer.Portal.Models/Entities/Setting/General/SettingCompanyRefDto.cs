using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Models
{
    public class SettingCompanyRefDto
    {
        public TimesheetOverdueScheduleType TimesheetOverdueScheduleType { get; set; }
        public TimeHourFormatType TimeHourFormatType { get; set; }
        public IEnumerable<Guid> InvoiceUserIds { get; set; }

        [JsonIgnore]
        public static SettingCompanyRefDto Default => new()
        {
            TimesheetOverdueScheduleType = TimesheetOverdueScheduleType.Weekly,
            TimeHourFormatType = TimeHourFormatType.TwentyFourHour,
            InvoiceUserIds = Array.Empty<Guid>()
        };
    }
}
