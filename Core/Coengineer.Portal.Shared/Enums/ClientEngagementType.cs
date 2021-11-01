using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ClientEngagementType
    {
        PurchaseOrder = 0,
        Contract = 1
    }
}
