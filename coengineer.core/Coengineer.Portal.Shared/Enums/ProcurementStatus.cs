using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProcurementStatus
    {
        None = 0,
        DraftInProgress,
        OrderRaised,
        ReworkRequired,
        OrderPlaced,
        Received,
        ApprovedForPayment,
        Billed,
        Delivered
    }
}
