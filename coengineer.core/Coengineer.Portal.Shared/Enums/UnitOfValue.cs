using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UnitOfValue
    {
        None = 0,
        Amount,
        Percentage,
        Hour
    }
}
