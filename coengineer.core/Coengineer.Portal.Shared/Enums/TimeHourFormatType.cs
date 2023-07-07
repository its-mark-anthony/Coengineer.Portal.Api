using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimeHourFormatType
    {
        None = 0,
        TwelveHour,
        TwentyFourHour,
    }
}
