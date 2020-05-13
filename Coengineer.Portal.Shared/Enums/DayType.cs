using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DayType
    {
        None = 0,
        HalfDay = 1,
        FullDay = 2
    }
}
