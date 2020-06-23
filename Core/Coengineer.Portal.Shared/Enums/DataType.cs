using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DataType
    {
        String = 0,
        Numeric = 1,
        Guid = 3,
        DateTime = 4
    }
}
