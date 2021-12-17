using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DataType
    {
        None = 0,
        String,
        Numeric,
        Date,
        DateRange,
        Time,
        Option,
        Guid,
        Boolean,
        Enum,
        Percentage
    }
}
