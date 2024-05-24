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
        public string CompanyName { get; set; }
        public Guid? CurrencyId { get; set; }
        public ThemeType ThemeType { get; set; }
        public string InvoiceTemplateColor { get; set; }

        // Ignore on UI
        public Guid? LogoAttachmentId { get; set; }

        [JsonIgnore]
        public static SettingCompanyRefDto Default => new()
        {
            TimesheetOverdueScheduleType = TimesheetOverdueScheduleType.Weekly,
            TimeHourFormatType = TimeHourFormatType.TwentyFourHour,
            InvoiceUserIds = Array.Empty<Guid>(),
            ThemeType = ThemeType.Light,
            InvoiceTemplateColor = "#084c5c"
        };
    }
}
