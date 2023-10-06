using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimePeriodType
    {
        None = 0,
        Monthly = 1,
        Quarterly = 2,
        Yearly = 3
    }
}
