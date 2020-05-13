using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DayType
    {
        HalfDay = 0,
        FullDay = 1
    }
}
