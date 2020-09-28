using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DataType
    {
        None = 0,
        String = 1,
        Numeric = 2,
        Date = 3,
        DateRange = 4,
        Time = 5,
        TimeRange = 6,
        Option = 7,
        Guid = 8,
        Custom = 9
    }
}
