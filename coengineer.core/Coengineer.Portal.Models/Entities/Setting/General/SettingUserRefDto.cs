using Coengineer.Portal.Shared;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Models
{
    public class SettingUserRefDto
    {
        public int UserTimesheetPartTimeHours { get; set; }
        public int UserTimeoffPartTimeHours { get; set; }

        public bool TimesheetRequired { get; set; }

        [JsonIgnore]
        public static SettingUserRefDto Default => new()
        {
            UserTimesheetPartTimeHours = 0,
            UserTimeoffPartTimeHours = 0,
            TimesheetRequired = false
        };
    }
}
