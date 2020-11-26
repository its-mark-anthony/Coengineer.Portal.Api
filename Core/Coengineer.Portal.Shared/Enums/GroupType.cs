using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum GroupType
    {
        None = 0,
        TimeRange,
        DateRange,
        Custom
    }
}
