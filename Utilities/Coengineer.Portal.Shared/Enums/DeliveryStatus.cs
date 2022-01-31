using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DeliveryStatus
    {
        None = 0,
        Draft = 1,
        Pending = 2,
        Received = 3,
    }
}
