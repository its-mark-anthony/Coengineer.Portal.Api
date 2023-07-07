using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimesheetOverdueScheduleType
    {
        None = 0,
        Daily,
        Weekly,
    }
}
