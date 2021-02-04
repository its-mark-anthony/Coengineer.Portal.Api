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
        Time = 4,
        Option = 5,
        Guid = 6,
        MultiSelect = 7
    }
}
