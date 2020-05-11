using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimeoffRange
    {
        HalfDay = 0,
        FullDay = 1
    }
}
