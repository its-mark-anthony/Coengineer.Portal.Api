using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DataOperator
    {
        None = 0,
        Count = 1,
        Sum = 2,
        Average = 3,
        Percentage = 4,
        Minimum = 5,
        Maximum = 6,
        Group = 99
    }
}
